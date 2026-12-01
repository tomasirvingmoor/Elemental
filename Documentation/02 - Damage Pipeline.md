---
title: Damage Pipeline
tags: [elemental-combat, damage]
updated: 2026-11-29
---

# Damage Pipeline (§12)

Entry point: `DamageManager.ProcessDamageRequest(DamageRequest)` — **static**, no MonoBehaviour, must be created manually (`new DamageManager()` is not the pattern; the class is all-static).

## Step-by-step mapping

| §12 step | Where in code | Status |
|---|---|---|
| 1. Hit detection | `Physics/HitDetector.OnTriggerEnter2D` / `TriggerHit` | ✅ |
| 2. Create `DamageRequest` | same call sites; ctor `(source, target, damageData)` | ✅ |
| 3. Confirm **DamageHit** | `OnDamageHit` + `CombatEventManager.TriggerDamageHit` — fires **before** calculation, so it also fires at 0 damage (§11) | ✅ |
| 4. Get TargetData | implicit: `request.target.stats / auraController / effectContainer` | ✅ |
| 5. Read current aura | `request.target.auraController.GetCurrentAura()` | ✅ |
| 6–7. Detect + process reaction | `ReactionSystem.Instance.ProcessReaction(...)` → `ReactionResult` | ✅ first-order, ⚠ [[04 - Aura System]] |
| 8. Applicable modifiers | `DamageData.affixes`, `reactionResult.damageModifiers`, `StormDamageEffect` | ✅ |
| 9–10. Scaling + AdditionalDamage | `CalculateDamage` — `sum(stat × multiplier) + additionalDamage` (§13, §15) | ✅ |
| 11. Damage affixes | `affix.bonus / 100f` added to one **additive** multiplier (§16) | ✅ |
| 12. Crit | `Random.value < critChance`; `critChance > 1` ⇒ guaranteed, **no clamp** (§18); Storm bonus added to crit damage here (§32) | ✅ |
| 13. Resistance | `1 - target.stats.GetStat(<Element>Resistance)` — 5 separate stats (§17), base 10% seeded from `CombatStatsProfile` | ✅ value is [[08 - Balance Placeholders]] |
| 14. Reaction modifiers | multiplicative loop over `damageModifiers` (§14) | ✅ |
| 15. **Flat DEF subtraction** | `damage -= target.stats.GetStat(StatType.DEF)` | ✅ user ruling 2026-11-27 |
| 16. FinalDamage | `Math.Max(0, damage)` | ✅ |
| 17. Apply to HP | `request.target.AdjustCurrentHP(-finalDamage)` | ✅ |
| 18. **DamageApplied** | only when `removed > 0`, i.e. HP truly decreased (§11) | ✅ |
| 19. Aura transition / aftermath | `reactionResult.auraTransition` → `ApplyAura`/`RemoveAura` + `TriggerAuraChanged` | ✅ after calculation, per §20 |
| 20. Additional reaction actions | `reactionResult.additionalActions` — Overload detonation lives here | ✅ |

> [!note] Aura **expiry** also raises `AuraChanged(None)` outside the damage path — `Combatant.Update()` → `AuraController.Tick()` (added 2026-11-29), see [[04 - Aura System]].

## Order matters

Affixes are **additive** (`1 + Σbonus`), reaction modifiers are **multiplicative** (`×1.5 ×1.2`) — §14 forbids mixing them. Crit is applied before resistance/DEF; DEF is last because it is a flat subtraction.

## Events are bridged, not duplicated

Every trigger publishes to **both** systems, so neither consumer set breaks:

- static `DamageManager.OnDamageHit / OnDamageApplied` — used by `UI/CombatUI`, `Test/CombatTest`, `Test/ElementalCombatDemo`
- instance `CombatEventManager.Instance` — `DamageHit, DamageApplied, ReactionTriggered, CombatantDied, EffectApplied, AuraChanged` (§35 list)

`CombatEventManager` self-creates a `DontDestroyOnLoad` GameObject on first access — which technically violates §3 principle 10 / §50's ban on `FindObjectOfType`-style lookups (it is a lazy singleton, not a scene lookup); it is a lazy singleton, not a scene lookup. Flagged in [[09 - Known Gaps and Deferred]].

Related: [[03 - Stats and HP Model]], [[05 - Reactions]]
