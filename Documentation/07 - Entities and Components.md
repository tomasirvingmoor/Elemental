---
title: Entities and Components
tags: [elemental-combat, entities]
updated: 2026-12-02
---

# Entities and Components

## `Combatant` (MonoBehaviour) — the component hub

Inspector fields: `faction`, `stats`, `auraController`, `effectContainer`, `targetingData`.

`Awake()` → `InitializeComponents()` (`virtual`, overridden by both subclasses):
- `stats = new StatContainer(this)` — plain C#
- `auraController = new AuraController(this)` — plain C#
- `effectContainer` = `GetComponent<EffectContainer>()` or `AddComponent` — **the only MonoBehaviour child**
- `targetingData = new TargetingData(this)` — plain C#

Health and death live here — see [[03 - Stats and HP Model]]. `TakeDamage(DamageRequest)` and `Die()` are `virtual` hooks; `TakeDamage` has an empty base body because `DamageManager` is the one that applies damage (§22).

`PlayerCombatant` / `EnemyCombatant` only set `faction` and add log lines / death hooks. No mechanical difference — faction is data, not behaviour (§5).

## `TargetingData` (§5)

`IsValidTarget(Combatant, TargetingRule)` with `TargetingRule = Self | Allies | Enemies | Everyone | Custom`. `Custom` currently returns `true` as a stub. `IsEnemy` treats **Neutral as enemy to everyone** — a design choice not spelled out in §5.

> [!note] §5 warning honoured: `if (target.IsPlayer)` appears nowhere in AoE code. Targeting goes through `TargetingData` / collider layers, not type checks.

## `HitDetector` (`Physics/HitDetector.cs`) — §38/§39 entry point

Inspector: `source`, `element`, `status`, `baseDamage`, `damageScale`. `OnTriggerEnter2D` grabs `Combatant` from the collider and builds `DamageData` with `AddScaling(StatType.ATK, damageScale)` + `additionalDamage = baseDamage`, then calls `DamageManager.ProcessDamageRequest`. Also `TriggerHit(Combatant)` for manual calls.

Requires: a 2D collider on the attack volume, `isTrigger` enabled, and a Rigidbody2D on the moving side. Nothing in the project configures layers yet — relevant when the scene is built.

## `ReactionEffectHandler` (`Effects/`) — **visuals only**

Holds 7 prefab slots and `Trigger<Name>Effect(Vector3)` methods that `Instantiate` + `Destroy(effectDuration)`. It is **not** the gameplay effects system (that is `EffectContainer`) and nothing in `DamageManager`/`ReactionSystem` calls it. The folder name `Effects/` is misleading; consider renaming to `Visuals/ReactionFX` later.

## Demo and input

- `Demo/PlayerController` — `Attack()` builds a Pyro status `DamageData` (100% ATK + 10 flat) and processes it; `ApplyElement` calls `auraController.ApplyAura(element, 10f)`
- `Demo/EnemyController`, `Demo/SimpleCombatTest` — same canonical API (Space = attack, 1 = Pyro, 2 = Hydro)
- `Input/PlayerMovement` — **rewritten 2026-12-02** per `Movement_Prompt.txt`: New Input System, 8-dir movement, dodge roll with stamina cost and layer-ignore i-frames; `rb.linearVelocity` (Unity 6 rename; `velocity` no longer exists). Details in [[12 - File Inventory]], rulings in [[10 - Decision Log]]

## UI

`CombatUI` (subscribes to the static `DamageManager` events, renders a rolling 1000-char log) and `HealthBar` (slider + fill colour thresholds at 60%/30%, `CurrentHP`/`MaxHP`).

## Beads (§40–§44) — scaffolding

`Bead`, `BeadGenerator` (picks from a legal `StatType` list), `BeadLoadout` (**empty set-bonus stubs**: comments say "2/4/6/8 piece" but apply nothing). Do not claim set bonuses work.

Related: [[01 - Architecture]], [[09 - Known Gaps and Deferred]]
