---
title: Architecture
tags: [elemental-combat, architecture]
updated: 2026-12-02
---

# Architecture

## Folder layout (`Assets/Scripts/Combat/`)

| Folder | Responsibility | Notes |
|---|---|---|
| `Core/Stats` | `StatContainer`, `StatType | Attribute math, §6 |
| `Core/Damage` | `DamageRequest`, `DamageData`, `DamageAffix`, `ReactionModifier`, `DamageManager`, `OverloadExplosion` | The pipeline of §12 |
| `Core/Modifiers` | `StatModifier`, `DamageModifier` | Data-only modifier wrappers |
| `Core/Targeting` | `CombatFaction`, `TargetingData`, `TargetingRule` | §5 — faction is not targeting |
| `Elements/` | Enums (`Element`, `AuraType`, `ReactionType`), `Aura`, `AuraController`, `ReactionSystem`, `ReactionResult`, all effects | Largest folder, 16 files |
| `Entities/` | `Combatant`, `PlayerCombatant`, `EnemyCombatant` | Component hubs |
| `Infrastructure/` | `CombatConstants`, `CombatExtensions`, `Events/CombatEventManager` | Cross-cutting helpers |
| `Physics/` | `HitDetector` | §38/§39 — 2D hit detection and AoE entry point |
| `Effects/` | `ReactionEffectHandler` | **Visuals only**, despite the folder name |
| `Visuals/` | `AuraParticleSystem` | Cosmetic |
| `Beads/` | `Bead`, `BeadGenerator`, `BeadLoadout` | §40–§44, mostly scaffolding |
| `Input/` | `PlayerMovement` | Movement module (`Movement_Prompt.txt`, 2026-12-02); stamina lives in `Core/Stamina/` |
| `UI/` | `CombatUI`, `HealthBar` | Reads HP via [[03 - Stats and HP Model]] |
| `Demo/` | `PlayerController`, `EnemyController`, `SimpleCombatTest` | Hand-testable behaviour |
| `Test/` | `CombatTest`, `BasicCombatTest`, `CombatExample`, `ElementalCombatDemo`, `CombatTestManager` | §53 test harnesses |
| `Editor/` | `CombatantEditor`, `CombatSystemSetupEditor` | Custom inspectors |

> [!warning] `Namespace.cs` is a dead file
> It contains only comments declaring an `Elemental.Combat` namespace that **nothing uses**. All 52 source files live in the **global namespace** — which is exactly why duplicate class names across folders produced CS0101 errors. Do not add a class name that already exists anywhere under `Combat/`.

## Canonical flow

```mermaid
flowchart LR
  HD[HitDetector / Demo / Effect tick] --> DR[DamageRequest]
  DR --> DM[DamageManager.ProcessDamageRequest]
  DM -->|status == true| RS[ReactionSystem.ProcessReaction]
  RS --> RR[ReactionResult]
  RR --> DM
  DM --> CALC[CalculateDamage]
  CALC --> HP[target.AdjustCurrentHP]
  HP --> EM[CombatEventManager + static events]
  RR --> AURA[auraController transition]
  RR --> FX[effectContainer.AddEffect]
  RR --> ACT[additionalActions e.g. OverloadExplosion]
```

## Hard architectural rules from the spec

- **`DamageManager` is the only place that applies damage** (§22, §56). `ReactionSystem` must never touch HP.
- **No per-element damage managers** (§17, §39). Resistance is chosen from `DamageData.Element` inside the one pipeline.
- **`AuraController` is the single source of truth for the current aura** (§20). The aura must not change before the current `DamageRequest` finishes calculating.
- **Faction ≠ targetability** (§5). `TargetingData.IsValidTarget` is separate from `CombatFaction`.

Related: [[02 - Damage Pipeline]], [[09 - Known Gaps and Deferred]]
