---
title: Reactions
tags: [elemental-combat, reactions]
updated: 2026-11-28
---

# Reactions (§22–§33)

Exactly **7 reaction types + Absorption**. `ReactionType` = `None, Vapor, Overload, Freeze, Burning, Storm, ElectroCharged, Absorption`. **Anything else is out of spec** — no Melt, no Swirl, no Quicken, no Crystallize.

## `ReactionSystem` (singleton, `Elements/ReactionSystem.cs`)

`ProcessReaction(Aura currentAura, Element incomingElement, DamageData, Combatant source, Combatant target) -> ReactionResult`

Guards in order:
1. `!damageData.status` → `ReactionType.None`, **aura untouched** (§10).
2. `currentAura.auraType == None` → no reaction; apply the incoming element as a fresh aura, duration 5.0s (§22/§23).
3. `incomingElement == Void` → **Absorption** regardless of element (§23 "any allowed aura + Void").
4. `reactionMap[currentAura.reactionElement][incomingElement]` → the reaction.

## First-order map (`InitializeReactionMap`) — symmetric (§24)

| Pair | Reaction | Aura after | Notes |
|---|---|---|---|
| Pyro ↔ Hydro | Vapor | None | incoming damage ×1.5 — [[08 - Balance Placeholders]] |
| Pyro ↔ Electro | Overload | None | spawns `OverloadExplosion` via `additionalActions` |
| Hydro ↔ Anemo | Freeze | `Freeze`, Hydro, 8.0s | §30 blocking deferred |
| Pyro ↔ Anemo | Burning | `Burning`, Pyro, 6.0s | adds `BurningEffect` |
| Electro ↔ Anemo | Storm | `Storm`, Electro, 7.0s | adds `StormDamageEffect` |
| Hydro ↔ Electro | ElectroCharged | None, Electro, 0s | adds `ElectroChargedEffect` (8.0s) — §29: **Effect, never an Aura** |
| Any aura + Void | Absorption | None | adds `AbsorptionEffect` (10.0s) |

> [!note] `reactionMap` is asymmetric in one place
> `Void` only lists `→ Anemo: Absorption`, but the dedicated Void check in step 3 fires for **any** aura, so the map entry is dead weight rather than a bug.

## `ReactionResult` (`Elements/ReactionResult.cs`)

`reactionType`, `auraTransition`, `effectsToApply`, `damageModifiers`, `additionalActions`, `reactionDamage` — matches §22's list except `effectsToRemove` and `additionalDamageRequests`, which the class does **not** have. Not needed by any implemented reaction yet.

`AuraTransition(newAuraType, newElement, duration)` — note the field is `newElement`; an earlier model wrote `reactionElement` here and broke `DamageManager`.

## Per-reaction spec summary

- **Vapor §27** — modifies the *incoming* DamageData via a reaction multiplier; after it, the old Pyro/Hydro aura is removed and **no new aura from the same hit**. `GetVaporModifiers(EM)` is suggested as a method name — not created, formula is balance-owned.
- **Overload §28** — original attack gets **no extra bonus**; a separate explosion hitbox with its own `DamageData` (`DamageSource.Reaction`) runs through `DamageManager`. 3 victims ⇒ 3 separate requests. → `Core/Damage/OverloadExplosion.cs`
- **Electro-Charged §29** — Effect, not Aura. Re-application: source replaced, timer refreshed, **no stacking**. Each tick uses the source's **current** EM. Default crit 20% / 100% (own values, not inherited from the character). Damage scales with the number of active carriers; global Combatant scanning per tick is forbidden — a registry is allowed.
- **Freeze §30** — is an Aura; movement/attack/action disabled **through state, not `if (isFrozen)` sprinkled in AI**. Special Freeze resistance: aura + visual still apply, but actions stay allowed.
- **Burning §31** — Aura with duration, periodic Pyro damage through `DamageManager`, `status = true`, keeps Pyro `reactionElement`. EM is **snapshotted at creation**; a fresh re-application snapshots again.
- **Storm §32** — Aura + linked `StormDamageEffect` + CritDamage bonus snapshotted at creation. The effect boosts **any** critical hit on the target regardless of element or `DamageSource`. When Storm leaves, the effect must leave with it.
- **Absorption §33** — buffs all damage of the absorbed element (including that element's reactions: Overload, Burning) **and** Void damage.

Related: [[04 - Aura System]], [[06 - Effects]]
