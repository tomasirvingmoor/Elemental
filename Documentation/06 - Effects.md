---
title: Effects
tags: [elemental-combat, effects]
updated: 2026-12-02
---

# Effect System (§34–§36)

## `EffectInstance` (`Elements/EffectInstance.cs`) — plain C#, not MonoBehaviour (§34)

Constructor `EffectInstance(Combatant source, Combatant target, float duration)`. Protected fields: `source, target, duration, remainingTime, name, isActive`.

Virtual lifecycle: `OnAttach()`, `OnUpdate(deltaTime)`, `OnExpire()`, `OnDetach()`, `Refresh(EffectInstance newEffect)`. Queries: `IsExpired()`, `GetRemainingTime()`, `GetName()`, `GetSource()`, `GetTarget()`.

> [!caution] Two things to know before extending
> 1. **`Refresh` sets `remainingTime = newEffect.duration`** — it reads the *incoming* effect's full duration, which is exactly §21/§29 "timer refreshed, no stacking".
> 2. **`OnExpire` can fire twice.** `EffectContainer.Update()` calls `effect.OnUpdate(dt)` → base `OnUpdate` calls `OnExpire()` when time runs out; the container then checks `IsExpired()` and calls `OnExpire()` **again** before removing. Harmless for logging, dangerous if `OnExpire` deals damage or mutates external state — `PyroMarkEffect` is the one that qualifies (see below).

## `EffectContainer` (MonoBehaviour, one per Combatant)

`AddEffect` — if an effect of the **same Type** exists, `Refresh()` is called instead of adding a duplicate (§29 "no stacking"). Also `RemoveEffect`, `HasEffect<T>`, `GetEffect<T>`, `ClearAllEffects`. Ticks all effects in `Update()` and removes expired ones back-to-front.

## The effect classes

| Class | Created by | What it does today | Wired into damage? |
|---|---|---|---|
| `BurningEffect` | `ReactionSystem` (Burning, 6.0s) | 1.0s tick, snapshots EM at creation, builds `DamageData(Pyro, status:true, Effect)`, `additionalDamage = 50 + savedEM*0.5` | **No — dead request** |
| `ElectroChargedEffect` | `ReactionSystem` (EC, 8.0s) | 0.5s tick, static `activeCarriers` list, crit 0.2/1.0, `20 + savedEM*0.3 + carriers*5` | **No — dead request** |
| `StormDamageEffect` | `ReactionSystem` (Storm, 7.0s) | exposes `GetCritDamageBonus() = 20 + EM/10` | **Yes** — `DamageManager` reads it on crit |
| `AbsorptionEffect` | `ReactionSystem` (Void, 10.0s) | stores absorbed element, `GetDamageBonus() = 10 + EM*0.2` | **No — never consulted** |
| `FreezeEffect` | `ReactionSystem` (Freeze rows, duration = row's `newAuraDuration` = 2.5s) | §30 action lock: `BlocksActions` = active AND target's `StatType.FreezeResistance < 0.5`; icy tint on the target `SpriteRenderer`, restored on expire/detach | n/a — gates actions via `Combatant.CanPerformAction()`, not damage |
| `PyroMarkEffect` | nothing in the combat system (only `Test/CombatExample` constructs one manually) | counts hits, on expire builds Hydro `DamageData` with ATK scaling 0.7/1.0/1.5 | **No — dead request** |

> [!info] FreezeEffect separation of concerns (user design 2026-12-02)
> The Freeze **aura** stays in `AuraController` (elemental aura, sec. 19); `FreezeEffect` is the runtime **state** that blocks movement/attacks/actions and owns the visual; `EffectContainer` owns its lifecycle. Systems never check `auraType == Freeze` or effect types directly — the single gate is `Combatant.CanPerformAction()` (dead OR no blocking freeze). Repeat application refreshes the lock through `EffectContainer.AddEffect → Refresh` (remainingTime = incoming duration, sec. 21). See [[10 - Decision Log]] 2026-12-02.

> [!bug] `BurningEffect.Tick()`, `ElectroChargedEffect.Tick()` and `PyroMarkEffect.TriggerMarkExplosion()` never send their request
> Each ends with a comment `// TODO: Send to DamageManager for processing` and simply drops the `DamageRequest`. So **Burning and Electro-Charged currently deal zero damage**, even though §31 and §29 explicitly require periodic damage through the shared `DamageManager`. This is inherited code, not a new regression. The fix is one line each (`DamageManager.ProcessDamageRequest(request);`), but it changes live behaviour and belongs with the scene test — tracked in [[09 - Known Gaps and Deferred]].

## `PyroMarkEffect` vs §36 — three deviations

1. §36: the Mark listens to **`DamageHit`** and counts *Pyro-element* hits. Reality: `RegisterPyroHit()` has **no subscriber**; only `Test/CombatExample.cs:140` calls it in a loop. Nothing in the combat system increments the counter.
2. Thresholds are coded as `pyroHits > 9 → 1.5`, `> 5 → 1.0`, else `0.7`. That maps to 10+/6–9/0–5 correctly **only because the boundaries use `>`**; §53 explicitly lists "correctly chooses threshold" as a test case, so keep this off-by-one in mind.
3. `OnExpire` triggers the explosion, and `OnExpire` is currently reachable twice (see caution above) ⇒ **the Mark explosion could deal damage twice** once requests are actually sent.

## Events available to effects (§35)

`DamageHit, DamageApplied, ReactionTriggered, CombatantDied, EffectApplied, AuraChanged` all exist on `CombatEventManager`. **`Tick` does not exist anywhere.** §35 also prefers *local* Combatant/EffectContainer events over global ones — the current design is global; noted in [[09 - Known Gaps and Deferred]].

Related: [[05 - Reactions]], [[08 - Balance Placeholders]]
