#!/usr/bin/env bash
# Compile only. No editor bootstrap, native calls, signing, or generated player.
set -euo pipefail
root=$(CDPATH= cd -- "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd -P)
assets="$root/Client/Tidewhirl/Assets"
[[ -d "$assets/Scripts" && -d "$assets/Editor" ]] ||
    { echo 'Missing Unity scripts under Client/Tidewhirl/Assets.' >&2; exit 1; }
: "${UNITY_MANAGED:?Set UNITY_MANAGED to the Editor Managed/UnityEngine directory}"
[[ -f "$UNITY_MANAGED/UnityEngine.CoreModule.dll" && -f "$UNITY_MANAGED/UnityEditor.CoreModule.dll" ]] ||
    { echo 'Missing Unity runtime or editor references.' >&2; exit 1; }
command -v dotnet >/dev/null || { echo 'Install .NET SDK 8.' >&2; exit 1; }
sdk=$(dotnet --list-sdks | awk '/^8\./ {version=$1; sub(/^[^[]*\[/,"");sub(/\]$/,"");dir=$0} END {if (version) print dir "/" version}')
[[ -n "$sdk" ]] || { echo '.NET SDK 8 is required.' >&2; exit 1; }
refs="$sdk/../../packs/NETStandard.Library.Ref/2.1.0/ref/netstandard2.1"
[[ -f "$refs/netstandard.dll" ]] || { echo 'Missing .NET Standard 2.1 references.' >&2; exit 1; }
mkdir -p "$root/Builds"
temp=$(mktemp -d "$root/Builds/csharp-XXXXXXXX")
trap 'rm -rf -- "$temp"' EXIT
runtime=()
while IFS= read -r -d '' file; do runtime+=("$file"); done < <(find "$assets/Scripts" -name '*.cs' -print0)
common=("$refs"/*.dll "$UNITY_MANAGED"/UnityEngine*.dll)
editor=("$UNITY_MANAGED"/UnityEditor*.dll)
compile() {
    dotnet "$sdk/Roslyn/bincore/csc.dll" -nologo -noconfig -nostdlib+ -target:library \
        -langversion:9.0 -deterministic+ "${common[@]/#/-reference:}" "$@"
}
for platform in UNITY_ANDROID UNITY_IOS; do
    defines="$platform,UNITY_6000_3_OR_NEWER,UNITY_6000_0_OR_NEWER,ENABLE_LEGACY_INPUT_MANAGER"
    compile -define:"$defines" -out:"$temp/Player.dll" "${runtime[@]}"
    compile -define:"$defines,UNITY_EDITOR" -out:"$temp/Assembly-CSharp.dll" \
        "${editor[@]/#/-reference:}" "${runtime[@]}"
    compile -define:"$defines,UNITY_EDITOR" -out:"$temp/Assembly-CSharp-Editor.dll" \
        "${editor[@]/#/-reference:}" -reference:"$temp/Assembly-CSharp.dll" "$assets"/Editor/*.cs
    printf '%s C# compilation passed.\n' "$platform"
done
