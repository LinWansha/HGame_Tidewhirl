#!/usr/bin/env bash
# Fast local checks. Native build, signing and mobile QA remain separate.
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."
python3 Tools/check-project.py
python3 Store/prepare.py
dotnet run -c Release --project Tests/Engine -- --balance
dotnet run -c Release --project Tests/Flow
if [[ -n "${UNITY_MANAGED:-}" ]]; then
    Tools/Unity/check-csharp.sh
else
    printf '%s\n' 'Skipped Unity reference compilation. Set UNITY_MANAGED to run it.'
fi
