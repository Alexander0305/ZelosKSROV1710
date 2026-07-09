# ROADMAP — One Unified Silkroad Emulator

Vision: absorb the logic and features of every open-source Silkroad emulator into a
single, maintainable codebase. We start from two C++ bases of the same lineage — **Zelos
(v1710)** as the bootable core and **eSRO** as the first additional source — then expand.

## Milestones

### M0 — Foundation (this phase) ✅ started
- [x] Vendor eSRO as a read-only reference (`esro-src/`, git-ignored).
- [x] Document unified architecture (`ARCHITECTURE.md`) and module map.
- [x] Keep Zelos bootable core build unbroken (separate build roots).
- [ ] Per-module porting plan (`esro-ports/STATUS.md`).

### M1 — Bootable unified core (next)
- [ ] Build the Zelos daemon chain on a dev machine (cert→global→gateway→agent→shard→game).
- [ ] Accept a real v1710 client login end-to-end.
- [ ] Add a smoke-test / headless client simulator to prove the handshake works.
- [ ] CI skeleton that at least configures (cmake) the core.

### M2 — Dedupe shared layers
- [ ] Single `Blowfish` implementation (drop eSRO's duplicate, reuse Zelos's).
- [ ] Single `khamaileon` (packet/security) layer.
- [ ] Single DB layer (`libdb`) absorbing eSRO `SQL`/`EPL`/`SOL`.
- [ ] One manager: reconcile Zelos `globald` with eSRO `MasterServer`
      (emblem/download states) — pick one as canonical, port the missing states.

### M3 — Port eSRO tooling into the unified tree
- [ ] `DropGenerator` → item-drop tooling callable from the core.
- [ ] `PKFM` → PK2 management utilities.
- [ ] `ServerList` / `eView` → ops/debug tooling.
- [ ] `SRNL` → nickname-list service.
- [ ] `AssasinBT` → review and port what is still relevant.

### M4 — Fold in MORE emulators (the "every emulator" goal)
Candidate C# / other emulators to study and harvest protocol + feature knowledge from
(note: these are different languages; treat as **reference**, not direct merge):
- `Phoenix` (C#/.NET Core, v188) — modern packet framework, good reference for handlers.
- `SilkroadProject` / `tanisman` (C#, Open Beta client) — gateway/game structure.
- `Demircivi/silkroad-emulator` (C#) — socket/packet reader/writer patterns.
- `skrillax` (Rust) — clean protocol/codec separation worth borrowing.
- `nodejs-sro-server` (JS) — minimal bootable reference.

For each: extract protocol knowledge + unique features, re-implement in the unified C++
core rather than carrying the foreign-language runtime.

### M5 — Feature parity & "mega" scope
- [ ] Full world simulation (spawn, movement, combat, skills, trading, jobs).
- [ ] Data tooling unified around one PK2 + DB pipeline.
- [ ] Pluggable emulator-adapter layer so logic from other emulators can be slotted in.

## Principles
- **Don't break the bootable core.** New integration is staged behind options / separate
  build roots until it compiles and runs.
- **Reference, then re-implement.** Foreign-language emulators inform the C++ core; we do
  not ship their runtimes.
- **One source of truth** for crypto, packet codec, and DB.
