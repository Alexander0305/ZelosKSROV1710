# Unified Silkroad Online Emulator

A single emulator that combines multiple open-source Silkroad Online emulators into one
project. **Base 1:** `ZelosKSROV1710` (C++/Qt, KSRO client **v1710**) — the bootable core.
**Base 2:** `eSRO` (`myildirimofficial/eSRO`, C++ — same lineage) — first additional
source, integrated as a reference + tooling tree.

Long-term goal: fold in "every other emulator" (see `ROADMAP.md`).

## Layout
- `CMakeLists.txt` — builds the **bootable core** (Zelos daemon chain).
- `esro-src/` — vendored **eSRO** source (git-ignored; `git clone` to fetch). Separate build root.
- `esro-ports/` — plan + ports of eSRO modules into the unified core (`STATUS.md`).
- `database/` — SQL schema for GlobalServer / GameServer.
- `config/` — world areas/zones.

## Docs
- `ARCHITECTURE.md` — module map, daemon flow, build & run for v1710.
- `ROADMAP.md` — phased plan toward the unified "mega" emulator.

## Quick build
```bash
cmake -S . -B build && cmake --build build      # core
cd esro-src && cmake -S . -B build && cmake --build build   # eSRO extras
# or: ./build.sh
```

## Daemon boot order (v1710)
`certd` → `globald` → `gatewayd` → `agentd` → `shardd` → `gamed`
Point a v1710 client's `DivisionInfo.txt` / `GateIP.txt` at the gateway host.

> Toolchain (CMake + Qt + MySQL) and runtime verification are required on your machine;
> this workspace's sandbox has no compiler, so nothing here has been built/run yet.
