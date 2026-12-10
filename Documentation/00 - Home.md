---
title: Home
tags: [moc, elemental-combat]
project: Elemental
updated: 2026-12-02
---

# Elemental Combat System — Documentation

> [!info] Language
> Notes are written in English because every identifier, spec quote and compiler message lives in English/C# code. Section numbers (`§n`) refer to `Elemental/Unity_Combat_System_AI_Prompt.txt` — the single source of truth.

**Spec file:** `C:/Projects/my-project/Elemental/Unity_Combat_System_AI_Prompt.txt` (56 sections)
**Code root:** `C:/Projects/my-project/Elemental/Assets/Scripts/Combat/`
**Engine:** Unity 6000.1.15f1, 2D, global C# namespace (no `Elemental.Combat` namespace in practice)

## Status

| Area | State |
|---|---|
| Compile | **0 errors, 12 warnings** (verified with Unity's own Roslyn, see [[11 - Compile Verification]]) |
| Damage pipeline | Implemented per [[02 - Damage Pipeline]] |
| HP model | `CurrentHP` separate from MaxHP, see [[03 - Stats and HP Model]] |
| Auras | Working for first-order reactions, see [[04 - Aura System]] |
| Transformed-aura rules §25–26 | **Implemented 2026-12-01**: §19 refactor (`ReactionRuleTable` SO + factory) and the 27-row `Assets/Data/ReactionRules.asset`, wired in the scene. See [[05 - Reactions]], [[13 - Backlog]] |
| Freeze §30 | **Implemented 2026-12-02 (code)**: `FreezeEffect` + `Combatant.CanPerformAction()` gate + `StatType.FreezeResistance` (user rulings in [[10 - Decision Log]]); 0 errors / 12 warnings headless. Awaiting user Unity-compile check → scene verification. See [[06 - Effects]] |
| Movement + Stamina (`Movement_Prompt.txt`) | **Implemented 2026-12-02 (code)**: `Core/Stamina/StaminaSystem.cs` + rewritten `Input/PlayerMovement.cs` (New Input System, 8-dir, dodge roll with layer-ignore i-frames). Same gate: user compile check → scene wiring (Rigidbody2D, components, custom layers). See [[13 - Backlog]] item 3 |
| Scene | **Built 2026-11-29**: `Assets/Scenes/AuraDamageTest.unity` (Main Camera + Player + Enemy, driver refs wired). Vapor boost verified 85 dmg via live-Editor repro |

## Map of content

- [[01 - Architecture]] — folders, layers, the canonical call flow
- [[02 - Damage Pipeline]] — all 20 steps of §12 mapped to real code
- [[03 - Stats and HP Model]] — StatType, formula of §6, CurrentHP/MaxHP/death
- [[04 - Aura System]] — Aura, AuraType, lifecycle rules
- [[05 - Reactions]] — what the spec demands vs what `ReactionSystem` actually does today
- [[06 - Effects]] — EffectContainer and the 5 effect classes, wired vs dead code
- [[07 - Entities and Components]] — Combatant hierarchy plus demo/input/UI/physics classes
- [[08 - Balance Placeholders]] — every made-up number, tagged and searchable
- [[09 - Known Gaps and Deferred]] — honest list of unfinished and ambiguous work
- [[10 - Decision Log]] — user rulings with dates, so nothing gets re-litigated
- [[11 - Compile Verification]] — how to get a real error list without opening the editor
- [[12 - File Inventory]] — all 58 `.cs` files and what each declares
- [[13 - Backlog]] — prioritized plan: §19 refactor, Freeze §30, movement+stamina module all closed in code; **next: user compile check → scene step** (freeze verification + movement wiring), then EC registry, dead tick damage, ChainSystem

## Working rules for contributors

1. **Code first, scene second.** The user must confirm 0 compile errors before any scene work. Never mix the two.
2. **Search before creating.** Duplicate classes in different folders caused 348 compile errors once (see [[10 - Decision Log]]).
3. **Never invent rules.** If §n does not define it, add a `TODO BALANCE` / `TODO SPEC` marker and log it in [[08 - Balance Placeholders]] or [[09 - Known Gaps and Deferred]].
4. **Exactly 5 elements, exactly 7 reactions + Absorption.** No `Melt`, no `Quicken`, nothing extra.
