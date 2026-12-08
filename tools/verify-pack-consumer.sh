#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd -- "$SCRIPT_DIR/.." && pwd)"
VERSION="$(sed -n 's/.*<Version>\(.*\)<\/Version>.*/\1/p' "$REPO_ROOT/Directory.Build.props" | head -n 1)"
SOURCE="$REPO_ROOT/artifacts/nuget"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

if [ -z "$VERSION" ]; then
    echo "error: package version not found in Directory.Build.props" >&2
    exit 1
fi

bash "$SCRIPT_DIR/pack.sh"
dotnet new console -n Live2DCSharpSDK.PackageSmoke -o "$WORK" --framework net10.0 --no-restore

for package in Framework App OpenGL Vulkan; do
    dotnet add "$WORK/Live2DCSharpSDK.PackageSmoke.csproj" package \
        "Live2DCSharpSDK.$package" \
        --version "$VERSION" \
        --no-restore
done

dotnet restore "$WORK/Live2DCSharpSDK.PackageSmoke.csproj" \
    --source "$SOURCE" \
    --source "https://api.nuget.org/v3/index.json"
dotnet build "$WORK/Live2DCSharpSDK.PackageSmoke.csproj" -c Release --nologo
echo "[pack-consumer] PASS version=$VERSION source=$SOURCE"
