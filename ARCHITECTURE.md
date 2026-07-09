# ARCHITECTURE — Unified Silkroad Online Emulator

This repository is the foundation of a single, unified Silkroad Online emulator that
combines multiple open-source emulators into one project. The **first base** is
**ZelosKSROV1710** (C++/Qt, targets the KSRO client **build v1710**). The **second base**
is **eSRO** (`myildirimofficial/eSRO`, C++ — same lineage as Zelos: it ships the same
`Blowfish`, `khamaileon`, `COPYING`/`LICENSE.HEADER`).

> The long-term goal is to fold "every other emulator" into this tree. eSRO is the first
> additional source we are integrating. See `ROADMAP.md`.

## Why two build roots (for now)

Zelos and eSRO share the same ancestry, so several targets collide if both are pulled
into one CMake invocation at the same time:

| Zelos target        | eSRO equivalent        | Collision? |
|---------------------|------------------------|------------|
| `blowfish`          | `Blowfish`             | yes        |
| `libkhamaileon`     | `khamaileon`           | yes        |
| `gatewayd`          | `GatewayServer`        | yes        |
| `agentd`            | `AgentServer`          | yes        |
| `globald`           | `MasterServer`         | conceptual overlap (manager) |
| `database`          | `Database` / `SQL`     | yes        |

To keep the **bootable v1710 core** (Zelos) from breaking, the two codebases are kept as
**independent build roots** inside this workspace:

- **Core (bootable):** the root `CMakeLists.txt` builds the Zelos daemon chain.
- **eSRO extras (reference + tools):** the `esro-src/` tree has its own `CMakeLists.txt`
  and builds the eSRO-only tooling. It is vendored read-only and is **git-ignored**
  (see `.gitignore`). Re-fetch with:
  `git clone --depth 1 https://github.com/myildirimofficial/eSRO.git esro-src`

Deep unification (sharing one `Blowfish`/`khamaileon`/DB layer, one manager) is a later
phase — see `ROADMAP.md`. The porting plan for each eSRO module lives in
`esro-ports/STATUS.md`.

## Unified module map

### Core daemons — Zelos (bootable v1710 chain)
Boot order is the standard SRO topology:

```
certd   (Certification / auth token)      -> globald
globald (Global Manager / world registry)-> gatewayd, agentd, shardd, gamed
gatewayd(Gateway / division + login)      -> agentd
agentd  (Agent / shard selection)         -> shardd
shardd  (Shard / download + world entry)  -> gamed
gamed   (Game / character + world sim)    <-> client
named   (Name discovery daemon)
```

Supporting libraries: `libauth` (Phoenix packet security), `libnet`, `libpacket`,
`libdb`, `libkhamaileon`, `libname`, `libpos`, `libphysic`, `libsso`, `blowfish`,
`services`, `config` (`world_areas.txt`, `world_zones.txt`).

### eSRO tooling (separate build root in `esro-src/`)
| Module         | Purpose (from source)                                  | Status |
|----------------|--------------------------------------------------------|--------|
| `MasterServer` | Coordinator: handshake/agent/shard/emblem/download states | reference (overlaps `globald`) |
| `DropGenerator`| Item drop-table generator                              | candidate to port |
| `PKFM`         | PK2 file manager                                       | candidate to port |
| `ServerList`   | Server-list / login helper                             | candidate to port |
| `eView`        | World/entity viewer                                    | candidate to port |
| `SRNL`         | Server-referenced nickname list                       | candidate to port |
| `EPL` / `SOL` / `SQL` | protocol/SQL helpers                            | merge into `libdb`/`libpacket` |
| `AssasinBT`    | Helper/bot tooling                                     | review |
| `Database` / `Blowfish` / `khamaileon` | shared libs (duplicate of Zelos)        | dedupe later |

## Dependencies

- **Core (Zelos):** C++ compiler, CMake, Qt (qmake present in tree → Qt4/Qt5), MySQL
  client dev libraries (the build uses `CMakeModules/FindMySQL.cmake`).
- **eSRO extras:** C++ compiler, CMake (or Qt/qmake for the `.pro`-only tools).

## Building

```bash
# Core (bootable v1710 chain)
cmake -S . -B build
cmake --build build

# eSRO extras (separate root)
cd esro-src && cmake -S . -B build && cmake --build build
```

A convenience wrapper is provided in `build.sh`.

## Running the bootable core (v1710)

1. Restore the database layout from `database/` (GlobalServer + GameServer scripts).
2. Configure `config/` world areas/zones and the daemon connection strings/IPs
   (certification IP must match the host running `certd`).
3. Start in order: `certd` → `globald` → `gatewayd` → `agentd` → `shardd` → `gamed`.
4. Point a v1710 client at the gateway: edit `DivisionInfo.txt` / `GateIP.txt`
   (in the client's `Media.pk2`) to the gateway host, and connect.

> **Note:** compilation and runtime verification must be performed on a machine with the
> toolchain above. This workspace's sandbox has no `cmake`/`qmake`/`dotnet`, so the boot
> has not been executed here — the code is the existing, unmodified Zelos bootable core.
