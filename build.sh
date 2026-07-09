#!/usr/bin/env bash
# Convenience build wrapper for the unified Silkroad emulator.
# Core (Zelos, bootable v1710) is built by default; eSRO extras are optional.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
BUILD_DIR="${BUILD_DIR:-build}"
JOBS="${JOBS:-$(nproc 2>/dev/null || echo 4)}"

build_core() {
  echo "==> Building unified core (Zelos v1710) in ${BUILD_DIR}/"
  cmake -S "$ROOT" -B "$ROOT/$BUILD_DIR"
  cmake --build "$ROOT/$BUILD_DIR" -j "$JOBS"
}

build_esro() {
  local esro="$ROOT/esro-src"
  if [ ! -d "$esro" ]; then
    echo "==> eSRO source not found. Fetching into esro-src/ ..."
    git clone --depth 1 https://github.com/myildirimofficial/eSRO.git "$esro"
  fi
  echo "==> Building eSRO extras in ${esro}/build/"
  cmake -S "$esro" -B "$esro/build"
  cmake --build "$esro/build" -j "$JOBS"
}

usage() {
  cat <<EOF
Usage: $0 [core|esro|all]
  core   build the bootable Zelos v1710 daemon chain (default)
  esro   build the eSRO extra tooling (separate build root)
  all    build both
EOF
}

case "${1:-core}" in
  core) build_core ;;
  esro) build_esro ;;
  all)  build_core; build_esro ;;
  -h|--help|help) usage ;;
  *) echo "Unknown target: $1"; usage; exit 1 ;;
esac
