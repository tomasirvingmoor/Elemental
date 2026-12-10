---
title: Balance Placeholders
tags: [elemental-combat, balance]
updated: 2026-12-10
---

# Balance Placeholders

Every number below is **not** spec-mandated (or is spec-quoted as an example). The spec says placeholders must be marked (§51, §55) and that invented formulas are forbidden — this is the complete inventory as of 2026-11-28.

> [!tip] Find them in code
> ```
> grep -rn "PLACEHOLDER\|TODO BALANCE\|Placeholder formula\|Default duration" Assets/Scripts/Combat
> ```

## Reaction / damage numbers

| Value | Location | Origin |
|---|---|---|
| Vapor multiplier **1.5×** | `Elements/ReactionSystem.cs:127` | user decision 2026-11-27 — §27 explicitly refuses to give a formula |
| Base resistance **10%** all 5 elements | defaults of `Core/Stats/CombatStatsProfile.cs` → `StatType.*Resistance` in the target's `StatContainer` (DamageManager step 13 reads the stat) | user decision 2026-11-27 for the value; 2026-11-29 moved from `BASE_RESISTANCE` constant to per-element stats (§17) |
| Overload explosion **200 + EM×1.5** | `Core/Damage/OverloadExplosion.cs` | §28 quotes it *as an example*, "placeholder, not final balance" |
| Overload radius **1.0 m** | same file | user decision 2026-11-27 ("базовый размер 1 метр, потом поправим") |
| Burning tick **50 + savedEM×0.5**, interval 1.0 s | `Elements/BurningEffect.cs` | invented by an earlier model; §31 defines the *mechanism* (snapshot EM, status=true) but no formula |
| EC tick **20 + savedEM×0.3 + carriers×5**, interval 0.5 s | `Elements/ElectroChargedEffect.cs` | invented; §29 says damage *depends on* carrier count but gives no formula |
| EC crit **0.2 / 1.0** | same file | **spec-confirmed** §29 (20% / 100%), not a guess |
| Storm crit bonus **20 + EM/10** | `Elements/StormDamageEffect.cs` | §32 quotes it as an example formula |
| Absorption bonus **10 + EM×0.2** | `Elements/AbsorptionEffect.cs` | invented; §33 says "gives a damage bonus", no value |
| Pyro Mark multipliers **0.7 / 1.0 / 1.5** at 0–5 / 6–9 / 10+ | `Elements/PyroMarkEffect.cs` | **spec-confirmed** §36 |
| Fresh status aura duration **5.0 s** | `Elements/ReactionSystem.cs` — two places since 2026-11-29: fresh application and same-element §21 refresh | chosen default; §21 defines replacement semantics, not the length |

## Durations (`Infrastructure/CombatConstants.cs`)

Pyro/Hydro/Electro aura 5.0s · Burning 6.0s · Freeze **2.5s** (user ruling 2026-12-02, was 8.0) · Storm 7.0s · PyroMark 10.0s · Absorption 10.0s · EC 8.0s · tick rates 1.0/0.5 · EC crit 0.2/1.0

## Freeze (§30) placeholders — 2026-12-02

| Value | Location | Origin |
|---|---|---|
| Freeze aura + lock duration **2.5 s** | `Assets/Data/ReactionRules.asset` (three `reaction: Freeze` rows, `newAuraDuration`) — the `FreezeEffect` duration is derived from the row, `CombatConstants.FREEZE_AURA_DURATION` mirrors it but is still non-authoritative | user ruling 2026-12-02 |
| Resistance threshold **0.5** (`FreezeResistance >= 0.5` = immune) | `Elements/FreezeEffect.cs BlocksActions` | consequence of the boolean-as-float stat; any profile seed uses exactly 1/0, so the midpoint is arbitrary but stable |
| Icy tint **(0.55, 0.85, 1.0)** on the target `SpriteRenderer` | `Elements/FreezeEffect.cs ApplyVisual` | **TODO ART** — pure placeholder, no art direction in spec |

## Fire Sword skill numbers (`Assets/Data/Skills/FireSwordScaling.asset`, 2026-12-10)

The §12 example table, transcribed into the scaling asset. The user deliberately overrode §12's cost placement on 2026-12-10: **the charged attack spends the stamina (20), both normals are free** — see [[10 - Decision Log]]. All values TODO BALANCE:

| Entry | ATK mult | Pyro status | Stamina cost |
|---|---|---|---|
| Normal 1 | 1.00 | false | 0 |
| Normal 2 | 1.50 | true | **0** (§12 had it at 20; moved to Charged by user ruling) |
| Charged | 2.00 | true | **20** (§12 left it empty; placed there by user ruling) |
| Dodge | 2.00 | true | 0 |

Entry choice for a normal hit is parity-based (`FireSwordBehaviour`: even `comboIndex` → normal1, odd → normal2, `NormalComboLength = 2`); parameters and stamina cost come from the selected entry. Element resistances all 0, crit all 0 (not part of §12). Hold threshold 0.5 s also comes from the earlier Weapon Animation spec, not this file.

## Movement / stamina (`Movement_Prompt.txt`, 2026-12-02)

The prompt *examples* set max 100 / regen 20/s / delay 1.5 s / rollDuration 0.5 s / iFrame 60%. Values **I chose** (all `[SerializeField]`, no magic numbers): `exhaustionExtraDelay` **1 s**, `moveSpeed` **5**, `rollCost` **25**, `rollSpeed` **10**, roll key **Space** (ПКМ rejected — the test driver owns RMB). TODO BALANCE.

> [!warning] Constants file is **not authoritative**
> `ReactionSystem` and `AuraController` hardcode literals (`5.0f`, `6.0f`, `7.0f`, `8.0f`, `10.0f`) instead of using `CombatConstants`. Changing a constant there will **not** change gameplay. Unify before tuning balance — see [[09 - Known Gaps and Deferred]].

## Unused / misleading constants

- `CombatConstants.DEFENSE_DIVISOR = 100f` — leftover of the invented `DEF/(DEF+100)` formula that was **removed** on 2026-11-27 in favour of flat subtraction (§12 step 15). Nothing reads it now.
- `CombatConstants.MAX_RESISTANCE = 0.75f`, `MIN_RESISTANCE = -0.5f` — never applied (clamping is not implemented; §17 gives no caps).
- `CombatConstants.MAX_CRIT_CHANCE = 1.0f` — **must stay unused**: §18 forbids clamping CritChance to 100%.

## Test-only numbers

`Test/` and `Demo/` set HP 1000/800/500, ATK 100/70, DEF 50/40, EM 150, and `PlayerController` attack = 100% ATK + 10 flat. These are scaffolding for the scene test, not game data.

Related: [[02 - Damage Pipeline]], [[10 - Decision Log]]
