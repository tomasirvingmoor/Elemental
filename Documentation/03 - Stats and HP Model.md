---
title: Stats and HP Model
tags: [elemental-combat, stats]
updated: 2026-11-29
---

# Stats and HP Model (§6)

## `StatType` (`Core/Stats/StatType.cs`) — 9 §6 members + 5 resistances (§17, added 2026-11-29)

`HP, HPPercent, ATK, ATKPercent, DEF, DEFPercent, EM, CritChance, CritDamage` — the canonical §6 list, order unchanged.

Appended after it: `PyroResistance, HydroResistance, ElectroResistance, AnemoResistance, VoidResistance` (§17; fractions, 0.1 = 10%). Appending keeps existing serialized `StatType` values unshifted. They live in `StatContainer` like every stat, so resistances can take flat/percent modifiers.

## Where stats come from (2026-11-29)

Base values are configured in `CombatStatsProfile` (ScriptableObject, `Core/Stats/`): hp/atk/def/em/critChance/critDamage + 5 resistances, defaults = the user's base set (1000/100/50/0, 5%/50%, all resists 10%). `ApplyTo(StatContainer)` writes them as base stats; runtime modification goes through `StatContainer` methods (SOs stay config-only per §46). SOs survive domain reloads, so they must never hold runtime state.

## The formula (§6 — must not be changed without approval)

```
FinalStat = BaseStat + Sum(FlatModifiers) + BaseStat * Sum(PercentModifiers)
```

Percent applies to the **base**, not to the already-inflated value. Example from the spec: Base ATK 100, Flat +15, Percent +30% → **145**.

Implemented in `StatContainer.GetStat(StatType)`. Flat and percent lists are separate dictionaries, so the two kinds can never be silently mixed (§14).

## HP is special: MaxHP vs CurrentHP

> [!important] Design decision (user, 2026-11-27)
> `CurrentHP` lives on **`Combatant`**, *not* in `StatContainer`. `StatType.HP` represents **MaxHP only**.

Reason: §6 demands `HP → MaxHP + CurrentHP`, but `StatType` (§6, fixed list) has no `CurrentHP` entry. Adding one would change the canonical enum; storing current HP as a "base stat" would let percent modifiers silently change max HP.

### `Combatant` API

| Member | Behaviour |
|---|---|
| `float MaxHP` | `stats.GetStat(StatType.HP)` — the modified, final max |
| `float CurrentHP` | lazily initialised to `MaxHP` on first read |
| `bool IsDead` | `currentHP <= 0` **and** health was initialised at least once |
| `void ResetHealth()` | `currentHP = MaxHP`, clears the death flag |
| `float AdjustCurrentHP(float amount)` | clamps to `[0, MaxHP]`, **returns the HP actually removed** |

Death: when the clamp lands on 0 and the target was alive, `CombatEventManager.Instance.TriggerCombatantDeath(this)` fires **once** (`deathAnnounced` guard), then `Die()`. `Die()` is `virtual`; `PlayerCombatant`/`EnemyCombatant` override it for game-over / loot hooks. §6 explicitly leaves post-death behaviour to "a separate system" — no corpse handling is implemented.

> [!note] Why `AdjustCurrentHP` returns a number
> §11 requires `DamageApplied` to fire **only if HP actually decreased**. Overheal, blocking, or a 0-damage hit must not raise it. The pipeline uses the return value as that test — see [[02 - Damage Pipeline]].

## Reading HP elsewhere

Use `Combatant.CurrentHP` / `.MaxHP`, or the `CombatExtensions` helpers `GetHealth()` / `GetMaxHealth()` / `IsAlive()` / `IsDead()` / `Heal(amount)`.

Do **not** reintroduce `stats.GetStat(StatType.HP)` as "current health" — that bug pattern was fixed in 8 files (`CombatExtensions`, `CombatUI`, `HealthBar`, `CombatTestManager`, `ElementalCombatDemo`, `SimpleCombatTest`, `CombatantEditor`, `BasicCombatTest`).

## Crit units

Everything in the codebase stores crit as **fractions**, not percents: `critChance = 0.2f` means 20%, `critDamage = 0.8f` means +80%. Multiplier is `1 + critDamage`. `StormDamageEffect` is the exception — it stores a **percent** (`20 + EM/10`) and `DamageManager` divides it by 100 before adding.

Related: [[07 - Entities and Components]], [[08 - Balance Placeholders]]
