#!/usr/bin/env bash
#
# 本地门禁: build -> 单元测试 (A + core) -> 可选集成门禁.
#
# 集成门禁依赖仓库外的 verify/ 脚本, 通过环境变量 TEAM_VERIFY_ROOT 定位:
#   TEAM_VERIFY_ROOT  run-smoke.sh 与 assert-acceptance.py 所在的目录.
#   LIVE2D_GPU_SMOKE  设置为 opengl / vulkan / all 时运行仓库内真实 GPU 冒烟.
# 未设置外部或内置集成门禁时只跑 build + 单元测试, 并明确打印跳过原因;
# 不假设普通 clone 里有 teams/ 目录.
#
# 环境变量:
#   LIVE2D_TEST_MODELS  模型夹具根目录, core 档必需 (缺失时 core 档失败, 不跳过).
#   TEAM_VERIFY_ROOT    可选, 集成门禁脚本所在目录.
#
set -euo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd -- "$SCRIPT_DIR/.." && pwd)"
SOLUTION="$REPO_ROOT/Live2DCSharpSDK.slnx"

echo "[run-gate] 1/3 build: $SOLUTION"
dotnet build "$SOLUTION" -m:1 --nologo

echo "[run-gate] 2/3 unit tests: all tiers"
echo "[run-gate]     LIVE2D_TEST_MODELS=${LIVE2D_TEST_MODELS:-<unset>}"
bash "$SCRIPT_DIR/run-tests.sh" all

echo "[run-gate] 3/3 integration gate"
VERIFY_ROOT="${TEAM_VERIFY_ROOT:-}"
GPU_SMOKE="${LIVE2D_GPU_SMOKE:-}"
RAN_INTEGRATION=0

case "$GPU_SMOKE" in
    opengl)
        bash "$SCRIPT_DIR/run-render-smoke.sh" opengl
        RAN_INTEGRATION=1
        ;;
    vulkan)
        bash "$SCRIPT_DIR/run-render-smoke.sh" vulkan
        RAN_INTEGRATION=1
        ;;
    all)
        bash "$SCRIPT_DIR/run-render-smoke.sh" opengl
        bash "$SCRIPT_DIR/run-render-smoke.sh" vulkan
        RAN_INTEGRATION=1
        ;;
    "")
        echo "[run-gate] 跳过仓库内 GPU 冒烟: 未设置 LIVE2D_GPU_SMOKE"
        ;;
    *)
        echo "[run-gate] error: LIVE2D_GPU_SMOKE must be opengl, vulkan, or all" >&2
        exit 1
        ;;
esac

if [ -z "$VERIFY_ROOT" ]; then
    if [ "$RAN_INTEGRATION" -eq 1 ]; then
        echo "[run-gate] PASS (unit tests + repository GPU smoke)"
        exit 0
    fi
    echo "[run-gate] 跳过集成门禁: 未设置 TEAM_VERIFY_ROOT (只跑 build + 单元测试)"
    echo "[run-gate] PASS (unit tests only, integration gate skipped)"
    exit 0
fi

SMOKE_SCRIPT="$VERIFY_ROOT/run-smoke.sh"
ACCEPTANCE_SCRIPT="$VERIFY_ROOT/assert-acceptance.py"
if [ -f "$SMOKE_SCRIPT" ]; then
    echo "[run-gate] smoke: $SMOKE_SCRIPT"
    bash "$SMOKE_SCRIPT"
    RAN_INTEGRATION=1
else
    echo "[run-gate] 跳过 smoke: 未找到 $SMOKE_SCRIPT"
fi

if [ -f "$ACCEPTANCE_SCRIPT" ]; then
    echo "[run-gate] acceptance: $ACCEPTANCE_SCRIPT"
    if command -v python >/dev/null 2>&1; then
        python "$ACCEPTANCE_SCRIPT"
    elif command -v python3 >/dev/null 2>&1; then
        python3 "$ACCEPTANCE_SCRIPT"
    else
        echo "[run-gate] error: acceptance 需要 python 或 python3" >&2
        exit 1
    fi
    RAN_INTEGRATION=1
else
    echo "[run-gate] 跳过 acceptance: 未找到 $ACCEPTANCE_SCRIPT"
fi

if [ "$RAN_INTEGRATION" -eq 0 ]; then
    echo "[run-gate] 跳过集成门禁: TEAM_VERIFY_ROOT 下未找到 run-smoke.sh / assert-acceptance.py"
    echo "[run-gate] PASS (unit tests only, integration gate skipped)"
    exit 0
fi

echo "[run-gate] PASS (unit tests + integration gate)"
