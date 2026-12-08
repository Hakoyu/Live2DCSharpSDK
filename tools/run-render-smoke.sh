#!/usr/bin/env bash
set -euo pipefail

BACKEND="${1:-}"
SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd -- "$SCRIPT_DIR/.." && pwd)"
FRAMES="${L2D_SMOKE_FRAMES:-30}"
TIMEOUT_SECONDS="${L2D_SMOKE_TIMEOUT_SECONDS:-45}"

if [ "$BACKEND" != "opengl" ] && [ "$BACKEND" != "vulkan" ]; then
    echo "usage: tools/run-render-smoke.sh {opengl|vulkan}" >&2
    exit 2
fi

if [ -z "${LIVE2D_MODEL_DIR:-}" ]; then
    echo "error: LIVE2D_MODEL_DIR is required for render smoke tests" >&2
    exit 1
fi
if [ ! -d "$LIVE2D_MODEL_DIR" ]; then
    echo "error: LIVE2D_MODEL_DIR does not exist: $LIVE2D_MODEL_DIR" >&2
    exit 1
fi

case "$BACKEND" in
    opengl)
        PROJECT="$REPO_ROOT/Live2DCSharpSDK.OpenGL.OpenTK/Live2DCSharpSDK.OpenGL.OpenTK.csproj"
        MARKER="OPENGL_SMOKE"
        ERROR_FIELD="glErrors"
        ;;
    vulkan)
        PROJECT="$REPO_ROOT/Live2DCSharpSDK.Vulkan.Silk/Live2DCSharpSDK.Vulkan.Silk.csproj"
        MARKER="VULKAN_SMOKE"
        ERROR_FIELD="validationErrors"
        ;;
esac

OUTPUT="$(mktemp)"
trap 'rm -f "$OUTPUT"' EXIT

echo "[render-smoke] backend=$BACKEND frames=$FRAMES project=$PROJECT"
set +e
L2D_SMOKE_FRAMES="$FRAMES" timeout "$TIMEOUT_SECONDS" dotnet run \
    --project "$PROJECT" \
    --no-restore \
    2>&1 | tee "$OUTPUT"
status=${PIPESTATUS[0]}
set -e

if [ "$status" -ne 0 ]; then
    echo "[render-smoke] FAIL: backend=$BACKEND exit=$status" >&2
    exit "$status"
fi

marker_line="$(grep -E "^${MARKER} " "$OUTPUT" | tail -n 1 || true)"
if [ -z "$marker_line" ]; then
    echo "[render-smoke] FAIL: missing $MARKER result marker" >&2
    exit 1
fi
if echo "$marker_line" | grep -qE "${ERROR_FIELD}=0([[:space:]]|$)"; then
    echo "[render-smoke] PASS: $marker_line"
else
    echo "[render-smoke] FAIL: $marker_line" >&2
    exit 1
fi
