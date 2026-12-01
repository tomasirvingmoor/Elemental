---
title: File Inventory
tags: [elemental-combat, reference]
updated: 2026-12-01
---

# File Inventory

56 .cs files under `Elemental/Assets/Scripts/Combat/` (54 + ReactionRule/ReactionRuleTable, 2026-12-01). Spec section numbers where applicable.

## Core — damage & stats

| Path | Contents | Spec |
|---|---|---|
| Core/Stats/StatType.cs | enum: 9 §6 members + 5 §17 resistances (appended 2026-11-29) | §6, §17 |
| Core/Stats/StatContainer.cs | Base + ΣFlat + Base×ΣPercent, SetBaseStat, GetStat, modifier add/remove | §6 |
| Core/Stats/CombatStatsProfile.cs | ScriptableObject: base stat + resistance config, `ApplyTo(StatContainer)`; runtime changes go through StatContainer only | §46 |
| Core/Modifiers/StatModifier.cs | flat/percent modifier record | §6 |
| Core/Modifiers/DamageModifier.cs | value + label (carries reaction multipliers) | §12 |
| Core/Damage/DamageData.cs | DamageData, struct Scaling, enum DamageSource | §8, §13 |
| Core/Damage/DamageRequest.cs | source/target/DamageData triple | §12 |
| Core/Damage/DamageAffix.cs | elemental affix, additive % bonus | §12 |
| Core/Damage/ReactionModifier.cs | storage only — **never read** by DamageManager | §12 |
| Core/Damage/DamageManager.cs | ProcessDamageRequest, CalculateDamage; step 13 reads target's `StatType.*Resistance` (BASE_RESISTANCE constant removed 2026-11-29) | §11, §12 |
| Core/Damage/OverloadExplosion.cs | static Detonate, Pyro, radius 1 m, 200 + EM × 1.5 | §28 |
| Core/Targeting/TargetingData.cs | TargetingData + enum TargetingRule | §5 |
| Core/Targeting/CombatFaction.cs | enum: Player, Enemy, Neutral | §5 |

## Elements — auras, reactions, effects

| Path | Contents | Spec |
|---|---|---|
| Elements/Element.cs | enum: Pyro, Hydro, Electro, Anemo, Void (**exactly 5**) | §9 |
| Elements/AuraType.cs | enum: None, Pyro, Hydro, Electro, Freeze, Burning, Storm — **no ElectroCharged** | §19 |
| Elements/Aura.cs | single aura value; **expiry via DateTime.Now** (caution) | §19–§21 |
| Elements/AuraController.cs | ApplyAura/RemoveAura, one-aura rule, GetAuraTypeFromElement (Anemo→None since 2026-12-01; Anemo auras exist only via reaction rules) | §19–§26 |
| Elements/ReactionSystem.cs | Rule-table lookup (§19 refactor 2026-12-01): guards → `rules.Find(auraType, incoming)` → factory `switch` attaching effects / Overload detonate; `rules` assigned by bootstrap, Void handled pre-table | §22–§33 |
| Elements/ReactionRule.cs | Serializable config row: requiredAura, incomingElement, reaction, changesAura + new aura fields, damageMultiplier, effectDuration | §19, §46 |
| Elements/ReactionRuleTable.cs | ScriptableObject list of ReactionRule, `Find(auraType, incoming)` first-match; CreateAssetMenu "Combat/Reaction Rules Table"; instance `Assets/Data/ReactionRules.asset` (27 rows, 2026-12-01) wired into the test driver | §23, §25–§26 |
| Elements/ReactionType.cs | 7 reactions + Absorption | §23, §26 |
| Elements/ReactionResult.cs | ReactionResult, AuraTransition | §25–§26 |
| Elements/EffectInstance.cs | abstract base: OnAttach/OnUpdate/OnExpire/OnDetach/Refresh | §34, §49 |
| Elements/EffectContainer.cs | attach/refresh/sweep container (double-OnExpire risk) | §34, §49 |
| Elements/BurningEffect.cs | 6 s DoT, EM snapshot, dead request | §31 |
| Elements/ElectroChargedEffect.cs | EC status, ticks 20 + EM×0.3 + carriers×5, crit 0.2/1.0, static activeCarriers unused | §29 |
| Elements/StormDamageEffect.cs | Storm aura damage effect, crit bonus 20 + EM/10 (**percent units**) | §32 |
| Elements/AbsorptionEffect.cs | 10 + EM×0.2 bonus, GetDamageBonus() never consulted | §33 |
| Elements/PyroMarkEffect.cs | 10 s, stacks, 0.7/1.0/1.5 at 0–5/6–9/10+, Hydro, dead request | §36 |

## Entities, visuals, demo

| Path | Contents |
|---|---|
| Entities/Combatant.cs | hub: stats, auraController, effectContainer, MaxHP/CurrentHP/IsDead/AdjustCurrentHP/ResetHealth, TakeDamage, Die |
| Entities/PlayerCombatant.cs · EnemyCombatant.cs | subclasses |
| Physics/HitDetector.cs | trigger/overlap → DamageRequest |
| Input/PlayerMovement.cs | movement (Unity 6 linearVelocity) |
| **LEGACY** — Demo/PlayerController.cs · EnemyController.cs · SimpleCombatTest.cs; Test/CombatTest.cs · CombatTestManager.cs · ElementalCombatDemo.cs · BasicCombatTest.cs · CombatExample.cs | **marked LEGACY 2026-12-01**: verified unused (zero scene/prefab references by GUID, zero references from active code, not in Build Settings beyond the new scene). Old demo/test drivers, pre-`AuraDamageTest` model. Since step 13 became a per-element stat these get **0% resistance** instead of the old flat 10% — user decision: leave as-is, do not migrate, do not read unless asked. Their HP/ATK/DEF/EM numbers are scaffolding |
| UI/CombatUI.cs · UI/HealthBar.cs | read CurrentHP/MaxHP |
| Visuals/AuraParticleSystem.cs | aura VFX (CS0108 warning) |
| Effects/ReactionEffectHandler.cs | reaction VFX only — **not** the gameplay effect system, nobody calls it |

## Infrastructure, beads, tooling

| Path | Contents |
|---|---|
| Infrastructure/CombatConstants.cs | durations / tick rates — **not authoritative**, code hardcodes literals; DEFENSE_DIVISOR now unused, MAX_CRIT_CHANCE must stay unused (§18) |
| Infrastructure/CombatExtensions.cs | GetHealth→CurrentHP, GetMaxHealth, Heal→AdjustCurrentHP |
| Infrastructure/Events/CombatEventManager.cs | global event hub + **static-event bridge** (§11 ↔ §35) |
| Namespace.cs | comments only — dead file |
| Beads/Bead.cs · BeadGenerator.cs · BeadLoadout.cs | §44 scaffolding, set bonuses are empty stubs |
| Editor/CombatantEditor.cs · CombatSystemSetupEditor.cs | inspector / setup helpers |
| Test/AuraDamageTestDriver.cs | 2026-11-29 test-scene driver: stats loaded from `CombatStatsProfile` SOs, reaction table from a `ReactionRuleTable` SO (assigned in Start; all three refs null-checked, 2026-12-01). LMB = Pyro status attack (100 % ATK), H = seed Hydro aura (5 s), R = reset; no FindObjectOfType; all six combat events logged to console |
| README.md · SYSTEM_IMPLEMENTATION_SUMMARY.md | stale, contradict current code — superseded by this vault |

Related: [[01 - Architecture]], [[09 - Known Gaps and Deferred]], [[11 - Compile Verification]]
