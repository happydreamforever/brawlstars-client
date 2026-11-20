# Phase 5 — Functional Gameplay Reconstruction

This checkpoint moves the project from metadata-only skeletons to a runnable gameplay core.

## Client-derived contracts preserved

- Unity editor target: 6000.3.9f1.
- Class names, inheritance, fields, method names/signatures, enum values and serialized TypeTree field types remain client-derived.
- Virtual slots were checked against metadata. `PersonController` virtual methods and `PlayerController`/`NPCController` overrides now match the recovered IL2CPP method slots.
- Existing BrawlerRootHolder / AttackEffect / Bullet serialized fields remain the source of projectile counts, spread angles, bullet flags, push/heal/poison/super flags, and prefab references.

## Functional bodies implemented in this phase

### Combat core

- `PersonController`: initialization, Rigidbody movement, HP/damage/heal/death/spawn, gem/Showdown counters, super charge/use, push/dash, poison/freeze, animator-safe helpers.
- `PlayerController`: base lifecycle overrides, keyboard/mouse WebGL fallback input, aim/super aim, attack/super dispatch, grass state.
- `NPCController`: NavMesh movement, team registration, target selection, follow/attack behavior, freeze/speed sync, basic wandering fallback.
- `AttackController`: 3-charge-style ammo bookkeeping from serialized `numAttacks`, reload, UI fill, attack effect rotation, ballistic detection.
- `AttackEffect`: serialized player/enemy projectile selection, spread/sequential emission, projectile instantiation and effect-only fallback.
- `Bullet`: travel coroutine, ballistic arc, collision filtering, damage/heal/push/poison, distance scaling, child bullets, spawned NPCs and effects.
- `SuperController`: shot/heal/dash execution using the recovered BrawlerStruct super fields.
- `PlayersHolder`: singleton, team collections, nearest/random target lookup and round stop/death helpers.

### Wiring/UI support

- `BrawlersConfig`: brawler lookup and deterministic address key mapping.
- `BrawlerRootHolder`: skin activation/material/controller application.
- `PlayerInfo`: HP-related hit display plus gem/Showdown counters.
- `SeveralAims`: recovered aim-array switching/accessors.
- `ConfigHolder`: singleton/readiness around the scene's recovered external config PPtrs, without inventing Addressable keys.
- `GameplayManager`: basic scene-round/end/win/lose flow.
- `AddressableSceneLoader`: local SceneManager fallback with progress UI.
- `ReconstructedCombatRuntime`: team and vector/damage helpers kept outside recovered classes.

## Explicitly not claimed as original

The above bodies are functional reconstructions. They are not decompiled original C# bodies. Specialized mode logic (Brawl Ball, Heist, Hot Zone, Bounty), exact historical bot heuristics, character-specific one-off super/effect classes, quests/menu economy, and original timing/tween polish remain for later phases.

## Audit

`tools/phase5_functional_audit.py` checks brace balance and remaining placeholder bodies in the core files. All Phase-5 core files have balanced braces. Remaining empty bodies are mostly constructors and mode/special-case functions listed for later reconstruction.

A full Unity compile was not executed in this container because Unity Editor / a C# SDK is not installed here. External package assembly restoration (Cinemachine, DOTween, Animation Rigging, Input System, AI Navigation, TMP, NativeWebSocket, Addressables) remains a separate build-enablement pass.
