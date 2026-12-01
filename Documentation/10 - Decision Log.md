---
title: Decision Log
tags: [elemental-combat, decisions]
updated: 2026-12-01
---

# Decision Log

Every ruling made **because the spec is silent, contradictory, or was violated by an earlier model**. Newest first. Spec section numbers cited; none of these invent mechanics beyond what the user approved.

## 2026-11-29 — Aura/damage test scene

| Question | Ruling |
|---|---|
| "Сопротивления равны 0" vs BASE_RESISTANCE 10 % | **Keep 10 %** — "resistances 0" means no extra per-combatant resistances; the base constant stays |
| Aura duration not observable in the console | **Both code fixes approved** (before scene work): expiry polling + log, §21 same-element refresh → [[04 - Aura System]] |
| Crit input "5 Crit Chance, 100 Crit Damage" | set as **fractions 0.05 / 1.0** (consistent with the 2026-11-27 units ruling) |
| LMB delivery | **direct `DamageRequest`** player → dummy enemy; no physics/raycast |
| Scene scope | 1 player + 1 dummy (no AI); stats 1000 HP / 100 ATK / 50 DEF / 5 CritChance / 100 CritDamage / 0 EM, no affixes; LMB = Pyro, 100 % ATK, status=true; all results as Unity console logs; no particles or complex graphics |

## 2026-11-27 — Damage & HP model

| Question | Ruling | Where implemented |
|---|---|---|
| StatType has one HP, §6 wants MaxHP **and** CurrentHP | **Separate CurrentHP field on Combatant**; StatType.HP is MaxHP only | Entities/Combatant.cs → [[03 - Stats and HP Model]] |
| Damage must actually reduce HP (§12 step 17) | AdjustCurrentHP(-x) clamps to [0, MaxHP] and **returns the removed amount** so DamageApplied fires only on a real decrease (§11) | same |
| Death announced twice? | deathAnnounced guard, TriggerCombatantDeath once, then Die() | same |
| DEF formula (previous model had written `1 − DEF/(DEF+100)`) | User: *"походу прошлая модель начала выдумывать правила. делай плоское вычитание."* → **flat damage − targetDEF**, then max(0, ·) (§12 step 15) | Core/Damage/DamageManager.cs |
| Per-element resistance values (§17 names them, gives no numbers) | **10 % for all five**, single BASE_RESISTANCE constant | same |
| Crit clamp | §18 **forbids** clamping CritChance to 100 % → Random.value < critChance, no Mathf.Min | same |
| Crit stored units | **fractions everywhere** (0.2 = 20 %); only StormDamageEffect stores percent and DamageManager divides by 100 | same |

## 2026-11-27 — Reactions and auras

| Question | Ruling |
|---|---|
| §26 format | *"после названия реакции идёт наличие ауры"* — the notation is `Reaction (aura present)`, and in first-order aura reactions **the consumed aura disappears** |
| Undocumented pairs | Hydro/Anemo + Freeze → **repeat Freeze, refresh aura**; Pyro/Anemo + Burning → **Burning**; Electro + Pyro → **Overload, aura removed** |
| Overload explosion element / size | **Pyro**, radius **1 m** (user: base size 1 m, adjust later), damage **200 + EM × 1.5** (§28 example) → Core/Damage/OverloadExplosion.cs |
| Vapor multiplier | spec gives **no** formula (§27) → keep **1.5×** as a tagged placeholder → [[08 - Balance Placeholders]] |
| ElectroCharged | **deferred until the scene works** — EC stays an EffectInstance (§29), not an aura; registry refactor on hold |
| Freeze action-blocking | **deferred**; must become a state, not `if (isFrozen)` (§30) |

## 2026-11-27 — Events

| Question | Ruling |
|---|---|
| §11 static OnDamageHit/OnDamageApplied vs §35 local events | **Bridge both.** CombatEventManager re-fires each static event so scene code can subscribe either way |
| DamageHit at 0 damage | must still fire (§11) → event raised **before** CalculateDamage |
| Tick event (§35) | not implemented → [[09 - Known Gaps and Deferred]] |

## 2026-11-28 — Process

- Code was verified at 0 errors → **only now** is scene work allowed (standing constraint: never mix code and scene in one step).
- Documentation moved to this vault; two stale .md files inside Assets/Scripts/Combat superseded.
- Working language of these notes: **English** (user allowed any language; code, spec terms and identifiers are English). Chat stays Russian per [[00 - Home]].

## 2026-11-29 — Test scene built via Unity CLI

- User confirmed compile (0 errors) → scene work unblocked; installed Unity CLI 1.1.0 + `com.unity.pipeline` 1.0.1 and drove the live Editor (gotcha: the package's Pipeline server only starts when the Editor window regains focus — `STATUS_PIPELINE_LOAD_PENDING` until then; also Git Bash mangles `/Player` handles → use `//Player` with `MSYS_NO_PATHCONV=1`).
- Scene `Assets/Scenes/AuraDamageTest.unity`: Main Camera, Player (PlayerCombatant + AuraDamageTestDriver, refs wired), Enemy (EnemyCombatant, dummy). Stats configured by the driver at `Start()`, not in the scene. Added to Build Settings.
- Fixed the pre-existing corrupted `.meta`/GUID errors (see [[09 - Known Gaps and Deferred]] → Fixed). Zero new console errors after all operations.

## 2026-11-29 — Vapor damage boost verified correct in the live Editor

- User reported that a Pyro hit on a Hydro-aured enemy did not show the 1.5x boost. Spec re-read (§12 steps 5-7/14/19, §20 no-early-mutation, §27 Vapor) and a controlled Play-mode repro via `unity command script eval` (`editor.playmode start` → seed `AuraType.Hydro` → one Pyro status `DamageRequest`, crit forced to 0 to remove randomness).
- Result: `ReactionTriggered: Vapor`, `DamageApplied: 85` (= 100 × 0.9 × 1.5 − 50, so the §14 modifier is applied before flat DEF), `AuraChanged: Enemy -> None` (§27: aura consumed, no new aura from the same attack). **No pipeline bug.**
- Cause in the user's run: no active Hydro aura at hit time — the scene has **no starting aura**, H seeds one for 5 s, and New Input System input only registers while the **Game view has focus**. Both hits took the "no aura" branch (40 dmg, `-> Pyro`).
- Open choice for the user: keep the manual H flow, or give the enemy a starting Hydro aura in `Start()` for easier testing. Not decided — do not change the scene until the user picks.
- Vapor's 1.5x stays a balance placeholder (§27 wants `GetVaporModifiers(EM)`); EM is 0 in the test stats, so the constant is currently equivalent.

## 2026-11-29 — Project put under Git and pushed to GitHub

- `git init` at `C:/Projects/my-project` (repo root = one level ABOVE the Unity project, so `Documentation/` is tracked too). Branch `master`, remote `origin` = `https://github.com/tomasirvingmoor/Elemental.git`, pushed.
- `.gitignore` gotcha: patterns must NOT be anchored with a leading slash — `Elemental/Library/` is 1.9 GB and `/[Ll]ibrary/` would not match it. Unanchored `Library/` etc. fix this. Also ignoring `*.csproj`/`*.sln`/`.vs/`/`UserSettings/`/`.qwen/`, plus Obsidian `workspace.json` (volatile UI state).
- `git add -A` initially failed with `Permission denied` on `Elemental/Temp/FSTimeGet-*` (Unity locks files there) — same ignore fix, not a repo problem.
- First commit `8cb5faf`: 229 files, 18044 insertions. Remote was created by the user from Visual Studio.

## 2026-11-29 — Manual H seeding stays; stats move to ScriptableObject profiles

- User decision on the open playtest question: **keep the manual H seed** — no starting aura on the enemy ("оставляй ручной сид"). The focus/timing note stays in [[09 - Known Gaps and Deferred]].
- New direction: enemies will have different stat sets in the game, configured via **ScriptableObject** (user ruling 2026-11-29). Base set: HP 1000, DEF 50, ATK 100, КШ 5%, КУ 50%, МС (EM) 0, all five resistances 10%.
- Implemented as `Core/Stats/CombatStatsProfile.cs` (SO, config-only per §46) + `ApplyTo(StatContainer)`. Because SO data persists between runs, runtime mutation must go through `StatContainer` (the separate stats class), never by writing back to the SO.
- Resistances are now real stats (user choice): 5 values **appended** to `StatType` (serialized members must not shift); `DamageManager` step 13 reads the target's per-element stat — closes the §17 deferral row in [[09 - Known Gaps and Deferred]]. `BASE_RESISTANCE` constant deleted.
- Note for balance tests: base set has КУ 50% → a crit hit is 85 (100×1.5×0.9−50), identical to a non-crit Vapor hit. The test profile asset should keep КД 100% so crit (130) stays distinguishable from Vapor (85) in the console — the in-game base profile remains 50%.
- `AuraDamageTestDriver` no longer hardcodes stats; it has `playerProfile`/`enemyProfile` SO refs. **Scene step done 2026-12-01** (compile confirmed by the user's Play run): `Assets/Data/BaseStatsProfile.asset` (defaults, КД 50%) and `Assets/Data/TestStatsProfile.asset` (КД 100%) created via `script eval`, both assigned to the driver, scene saved. Live Play-mode check: enemy HP 1000→960 on a forced-no-crit status Pyro hit (= 40, pipeline math), stats read back exactly as configured, zero console errors.

- Side effect of step-13-as-stat: old demo/test scripts (`Test/BasicCombatTest.cs`, `Test/CombatExample.cs`) never seed the new resistance stats, so their targets get **0%** resistance instead of the old flat 10%. **User decision 2026-12-01: do not migrate.** Verified all 8 legacy candidates (`Test/CombatTest · CombatTestManager · ElementalCombatDemo · BasicCombatTest · CombatExample`, `Demo/SimpleCombatTest · PlayerController · EnemyController`) are unused — zero scene/prefab GUID references, zero active-code refs — and added a `// LEGACY` header to each so they are skipped when reading. See [[12 - File Inventory]].

## Standing rules from the user

> [!important] Never break these
> 1. No work on code **and** scene simultaneously — compile first, user checks, then scene.
> 2. Before creating a file, search the project for an existing one with the same purpose.
> 3. Anything unclear in the spec: do **not** invent — re-read the prompt or ask.

## 2026-12-01 — Backlog note created; ReactionRule storage = hybrid SO + factory

- User: keep a backlog, add "figure out Freeze implementation" to it → `[[13 - Backlog]]` (prioritized plan; 09 stays the gap catalog).
- **ReactionRule refactor architecture (user choice): hybrid — SO table + factory code.** `ReactionRule : ScriptableObject` holds pure data (matchAuraType, incomingElement, resultReaction, new aura type/element, duration, damage multiplier); the matched rule's type-specific behavior (Overload detonate, effect instances, Vapor modifier) is assembled by a factory `switch` in `ReactionSystem` — assets cannot carry delegates. Follows §46 (config in SO), moves the hardcoded 5/6/7/8 s durations into assets, and fixes the Anemo→Storm bug by design (aura type comes from the matched rule). Full plan in [[13 - Backlog]] item 1.
- Freeze stays **blocked on user answers** (§26 explicitly says ask, §30's "special Freeze resistance" has no defined data model). Questions listed in [[13 - Backlog]] item 2.

Related: [[02 - Damage Pipeline]], [[05 - Reactions]]
