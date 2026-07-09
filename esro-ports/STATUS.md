# eSRO → Unified Core : Porting Status

eSRO (`esro-src/`, vendored read-only) is the first additional emulator folded into the
unified tree. This file tracks each eSRO module: what it does, its Zelos equivalent, and
the planned action. Actions: **ADOPT** (use eSRO's as-is in its own build root),
**PORT** (re-implement logic into the unified core), **DEDUPE** (merge into an existing
Zelos lib), **REVIEW** (decide later), **SKIP**.

| Module | Role | Zelos equivalent | Action | Priority | Notes |
|--------|------|------------------|--------|----------|-------|
| `Blowfish` | Blowfish cipher | `blowfish` | DEDUPE | P2 | identical lineage; keep Zelos's |
| `khamaileon` | Security / packet helpers | `libkhamaileon` | DEDUPE | P2 | keep Zelos's |
| `SQL` / `EPL` / `SOL` | SQL / protocol helpers | `libdb`, `libpacket` | DEDUPE | P3 | merge helpers into core libs |
| `GatewayServer` | Gateway daemon | `gatewayd` | REVIEW | P3 | Zelos's is v1710; eSRO's is older client |
| `AgentServer` | Agent daemon | `agentd` | REVIEW | P3 | same as above |
| `Database` | DB schema/scripts | `database/` | REVIEW | P3 | compare schemas |
| `MasterServer` | Coordinator (handshake/agent/shard/emblem/download) | `globald` | PORT | P1 | port emblem + download states into `globald` |
| `DropGenerator` | Item drop-table generator | — | PORT | P2 | useful standalone tool |
| `PKFM` | PK2 file manager | — | PORT | P2 | tooling |
| `ServerList` | Server-list / login helper | — | PORT | P3 | ops tooling |
| `eView` | World/entity viewer | — | PORT | P3 | debug tooling |
| `SRNL` | Server-referenced nickname list | — | PORT | P3 | service |
| `AssasinBT` | Helper/bot tooling | — | REVIEW | P4 | relevance TBD |

## How to port a module
1. Read the eSRO source under `esro-src/<Module>/`.
2. Identify the crypto/codec/DB calls it makes (Blowfish, khamaileon, SQL).
3. Re-implement against the unified core's `blowfish` / `libkhamaileon` / `libdb`.
4. Add a CMake target under `esro-ports/<module>/` and wire it from a guarded
   `add_subdirectory(esro-ports)` in the root `CMakeLists.txt` (option `BUILD_ESRO_PORTS`).
5. Add a unit/smoke test before marking DONE.
