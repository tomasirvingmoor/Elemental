---
title: Reactions
tags: [elemental-combat, reactions]
updated: 2026-12-02
---

# Reactions (§22–§33)

Exactly **7 reaction types + Absorption**. `ReactionType` = `None, Vapor, Overload, Freeze, Burning, Storm, ElectroCharged, Absorption`. **Anything else is out of spec** — no Melt, no Swirl, no Quicken, no Crystallize.

## `ReactionSystem` (singleton, `Elements/ReactionSystem.cs`)

`ProcessReaction(Aura currentAura, Element incomingElement, DamageData, Combatant source, Combatant target) -> ReactionResult`

Guards in order (post-§19-refactor, 2026-12-01):
1. `!damageData.status` → `ReactionType.None`, **aura untouched** (§10).
2. `rules == null` → error log, `None` — no hardcoded fallback (§19: nothing invented when config is missing).
3. `incomingElement == Void` → **Absorption** if the aura is active, regardless of element (§23 "any allowed aura + Void"); no active aura → plain `None`. Handled before the table because it keys on element, not aura type.
4. `rules.Find(currentAura.auraType, incomingElement)` → the reaction. **`reactionMap` is deleted** — matching is on `AuraType`, never on `reactionElement` (§19). An inactive aura matches the `requiredAura = None` rows (fresh application). No row matched → `None`, aura untouched (§25 "НЕ придумывать").

## The rule table (§19 refactor)

`ReactionRuleTable : ScriptableObject` holds an ordered `List<ReactionRule>`; each row is data: `requiredAura`, `incomingElement`, `reaction`, `changesAura` + `newAura/newAuraElement/newAuraDuration`, `damageMultiplier`, `effectDuration`. `ReactionSystem` turns a matched row into `ReactionResult`: modifier and aura transition from the row; effects (`FreezeEffect`/`BurningEffect`/`StormDamageEffect`/`ElectroChargedEffect`) and the Overload detonate delegate from a factory `switch` (they cannot live in an asset). The table instance is `Assets/Data/ReactionRules.asset` — **27 rows, authored 2026-12-01** via CLI `script eval`, assigned to `AuraDamageTestDriver.reactionRules` (scene saved). Vapor live-verified 85 dmg. Full row inventory: [[13 - Backlog]] item 1.

| Row (as designed) | Reaction | Aura after | Notes |
|---|---|---|---|
| Pyro aura + Hydro / Hydro aura + Pyro | Vapor | None | row `damageMultiplier` 1.5 — [[08 - Balance Placeholders]] |
| Pyro aura + Electro / Electro aura + Pyro | Overload | None | factory adds `OverloadExplosion` via `additionalActions` |
| Hydro aura + Anemo | Freeze | `Freeze`, Hydro, 2.5s | factory adds `FreezeEffect` (action lock, §30 — duration follows the row's `newAuraDuration`) |
| Pyro aura + Anemo | Burning | `Burning`, Pyro, 6.0s | factory adds `BurningEffect` |
| Electro aura + Anemo | Storm | `Storm`, Electro, 7.0s | factory adds `StormDamageEffect` |
| Hydro aura + Electro / Electro aura + Hydro | ElectroCharged | None (Electro 0s) | factory adds `ElectroChargedEffect` (8.0s) — §29: **Effect, never an Aura** |
| Any active aura + Void | Absorption | None | code guard (not a row) adds `AbsorptionEffect` (10.0s) |
| None + Pyro/Hydro/Electro | None | own aura, 5.0s | fresh application; **no None+Anemo row** — no Anemo aura exists (§19), raw Anemo leaves nothing |
| §21/§25–§26 rows | various | see [[13 - Backlog]] item 1 | same-element refresh + all transformed-aura pairs, explicit per row; §24 symmetry is one-directional for Anemo (no Anemo aura to be the required side) |

> [!note] §24 symmetry
> Ordinary reactions must not depend on operand order — but for Anemo pairs only one order is reachable in play (Anemo can be incoming, never the standing aura), so the §23 "Anemo + Hydro" spellings collapse onto the same single rows.

## `ReactionResult` (`Elements/ReactionResult.cs`)

`reactionType`, `auraTransition`, `effectsToApply`, `damageModifiers`, `additionalActions`, `reactionDamage` — matches §22's list except `effectsToRemove` and `additionalDamageRequests`, which the class does **not** have. Not needed by any implemented reaction yet.

`AuraTransition(newAuraType, newElement, duration)` — note the field is `newElement`; an earlier model wrote `reactionElement` here and broke `DamageManager`.

## Per-reaction spec summary

- **Vapor §27** — modifies the *incoming* DamageData via a reaction multiplier; after it, the old Pyro/Hydro aura is removed and **no new aura from the same hit**. `GetVaporModifiers(EM)` is suggested as a method name — not created, formula is balance-owned.
- **Overload §28** — original attack gets **no extra bonus**; a separate explosion hitbox with its own `DamageData` (`DamageSource.Reaction`) runs through `DamageManager`. 3 victims ⇒ 3 separate requests. → `Core/Damage/OverloadExplosion.cs`
- **Electro-Charged §29** — Effect, not Aura. Re-application: source replaced, timer refreshed, **no stacking**. Each tick uses the source's **current** EM. Default crit 20% / 100% (own values, not inherited from the character). Damage scales with the number of active carriers; global Combatant scanning per tick is forbidden — a registry is allowed.
- **Freeze §30** — is an Aura **and** a runtime `FreezeEffect`. Movement/attack/action disabled **through one state gate** (`Combatant.CanPerformAction()`), not `if (isFrozen)` sprinkled in AI or movement code. Special Freeze resistance (`StatType.FreezeResistance`, boolean-like): aura + visual still apply, actions stay allowed. 2026-12-02 → [[06 - Effects]], [[10 - Decision Log]]
- **Burning §31** — Aura with duration, periodic Pyro damage through `DamageManager`, `status = true`, keeps Pyro `reactionElement`. EM is **snapshotted at creation**; a fresh re-application snapshots again.
- **Storm §32** — Aura + linked `StormDamageEffect` + CritDamage bonus snapshotted at creation. The effect boosts **any** critical hit on the target regardless of element or `DamageSource`. When Storm leaves, the effect must leave with it.
- **Absorption §33** — buffs all damage of the absorbed element (including that element's reactions: Overload, Burning) **and** Void damage.

Related: [[04 - Aura System]], [[06 - Effects]]
