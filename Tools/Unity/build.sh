#!/usr/bin/env bash
# Run in a disposable copy so Unity cannot persist signing settings in the checkout.
set -euo pipefail
umask 077
root=$(CDPATH= cd -- "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd -P)
project="$root/Client/Tidewhirl"
if [[ -n "${UNITY_EDITOR:-}" && "$UNITY_EDITOR" != /* ]]; then
    UNITY_EDITOR="$PWD/$UNITY_EDITOR"
fi
cd "$root"
fail() { printf 'Tidewhirl: %s\n' "$*" >&2; exit 1; }
mode=${1:-}
case "$mode" in
    apk) target=Android; method=DevelopmentApk; artifact=Android/Tidewhirl-dev.apk ;;
    aab) target=Android; method=ReleaseAab; artifact=Android/Tidewhirl.aab ;;
    ios) target=iOS; method=ExportIos; artifact=iOS/Unity-iPhone.xcodeproj/project.pbxproj ;;
    *) fail 'Usage: Tools/Unity/build.sh apk|aab|ios' ;;
esac
require_env() {
    local key
    for key in "$@"; do
        [[ -n "${!key:-}" ]] || fail "Set $key in the build environment."
    done
}
if [[ "$mode" != apk ]]; then
    require_env SUPPORT_URL PRIVACY_URL BUILD_NUMBER
    [[ "$SUPPORT_URL" == https://* && "$PRIVACY_URL" == https://* ]] || fail 'Use HTTPS links.'
    [[ "$BUILD_NUMBER" =~ ^[1-9][0-9]{0,9}$ && "$BUILD_NUMBER" -le 2100000000 ]] ||
        fail 'Use a positive BUILD_NUMBER up to 2100000000.'
fi
if [[ "$mode" == aab ]]; then
    require_env ANDROID_KEYSTORE ANDROID_KEYSTORE_PASS ANDROID_KEY_ALIAS ANDROID_KEY_PASS
    [[ "$ANDROID_KEYSTORE" == /* && -f "$ANDROID_KEYSTORE" && -r "$ANDROID_KEYSTORE" ]] ||
        fail 'ANDROID_KEYSTORE must name a readable, absolute keystore file.'
elif [[ "$mode" == ios ]]; then
    require_env APPLE_TEAM_ID
    [[ "$APPLE_TEAM_ID" =~ ^[A-Z0-9]{10}$ ]] || fail 'Check APPLE_TEAM_ID.'
    [[ ! -e Builds/iOS ]] || fail 'Move the previous Builds/iOS project before exporting again.'
fi
[[ -f "$project/ProjectSettings/ProjectVersion.txt" && -f "$project/Packages/manifest.json" ]] ||
    fail 'Missing Unity project files under Client/Tidewhirl.'
version=$(awk '/^m_EditorVersion:/{print $2}' "$project/ProjectSettings/ProjectVersion.txt")
if [[ -z "${UNITY_EDITOR:-}" ]]; then
    case "$(uname -s)" in
        Darwin) UNITY_EDITOR="/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity" ;;
        *) UNITY_EDITOR="${HOME:-}/Unity/Hub/Editor/$version/Editor/Unity" ;;
    esac
fi
[[ -x "$UNITY_EDITOR" && -f "$UNITY_EDITOR" ]] ||
    fail "Set UNITY_EDITOR to the activated Unity $version executable."
[[ -f "$project/Assets/Brand/AppIcon.png" ]] || fail 'Missing Client/Tidewhirl/Assets/Brand/AppIcon.png.'
[[ ! -e "$project/Assets/Resources/PublicLinks.json" ]] || fail 'PublicLinks.json must be generated at build time.'

mkdir -p Builds Logs
export TIDEWHIRL_STAGING
TIDEWHIRL_STAGING=$(mktemp -d "$root/Builds/unity-$mode-XXXXXXXX")
trap 'rm -rf -- "$TIDEWHIRL_STAGING"' EXIT
touch "$TIDEWHIRL_STAGING/.tidewhirl-staging"
cp -R "$project/Assets" "$project/Packages" "$project/ProjectSettings" "$TIDEWHIRL_STAGING/"
log="$root/Logs/unity-$mode.log"
"$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$TIDEWHIRL_STAGING" \
    -buildTarget "$target" -executeMethod "Tidewhirl.MobileBuild.$method" -logFile "$log" ||
    fail "Unity failed. See $log"
[[ -s "$TIDEWHIRL_STAGING/Output/$artifact" ]] || fail "Missing build result. See $log"
if [[ "$mode" == ios ]]; then
    mv "$TIDEWHIRL_STAGING/Output/iOS" Builds/iOS
else
    mkdir -p Builds/Android
    mv "$TIDEWHIRL_STAGING/Output/$artifact" "Builds/$artifact"
    # Keep optional Unity symbol archives next to their corresponding binary.
    for archive in "$TIDEWHIRL_STAGING"/Output/Android/*.zip; do
        if [[ -f "$archive" ]]; then mv "$archive" Builds/Android/; fi
    done
fi
printf 'Built %s/Builds/%s\n' "$root" "$artifact"
