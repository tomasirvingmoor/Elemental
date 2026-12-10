---
title: Known Gaps and Deferred
tags: [elemental-combat, backlog]
updated: 2026-12-02
---

# Known Gaps and Deferred Work

Verified against the code on 2026-11-28 (compile status: [[11 - Compile Verification]]). Ordered by how soon they block the user.

## Test scene — built 2026-11-29 (playtest pending)

`Assets/Scenes/AuraDamageTest.unity`, created via the Unity CLI against the live Editor (Pipeline package `com.unity.pipeline` 1.0.1, added to `Packages/manifest.json`). Contents:

| Object | Components | Notes |
|---|---|---|
| Main Camera | Camera, AudioListener | from the default template |
| Player | PlayerCombatant, AuraDamageTestDriver | stats loaded in `Start()` from `CombatStatsProfile` SOs (driver refs `playerProfile`/`enemyProfile`) — **assets created 2026-12-01 and assigned: both refs → `Assets/Data/TestStatsProfile.asset` (КД 100%)** |
| Enemy | EnemyCombatant | dummy, no AI, no collider — hit via direct `DamageRequest` |

Driver `[SerializeField]` refs `player`/`enemy` wired to the two combatants. Scene added to Build Settings (index 1). Console after scene work: **no new errors** (35 `does not have a valid GUID` errors were pre-existing corruption, see Fixed section). Old scenes `SampleScene.unity` / `ElementalCombatTestScene.unity` (previous model's) remain but are unused by this test.

## Blockers for the test scene

1. ~~No scene built~~ → **done 2026-11-29**, see above. **Vapor boost verified in the live Editor** (Play mode + `script eval` repro: 85 dmg = 100×0.9×1.5−50, `ReactionTriggered: Vapor`, aura → None; see [[10 - Decision Log]]). **Manual H seeding stays** (user decision 2026-11-29: "оставляй ручной сид" — no starting aura). Reminder for playtests: the H key only registers while the **Game view has focus** and the aura lasts 5 s, which is why the first playtest looked like a missing boost. **Stats-via-ScriptableObject verified 2026-12-01**: profiles created (`BaseStatsProfile` default КД 50%, `TestStatsProfile` КД 100%), both assigned to the driver, scene saved; live Play-mode repro reads HP 1000 / PyroRes 0.1 / DEF 50 / КШ 0.05 / КД 1.0 and a status Pyro hit lands **exactly 40** (100×0.9−50, crit forced 0), no console errors.
2. **`FindObjectOfType` in 6 places** — 6 × CS0618 warnings **and** a §3 (principle 10) / §50 violation. `Demo/SimpleCombatTest.cs:13,18`, `Demo/PlayerController.cs:61`, `Test/CombatTestManager.cs:33,38`, `UI/HealthBar.cs:21`. The new scene uses none of those scripts (driver-only), so this no longer blocks testing — cleanup still owed in the old Demo/Test code.
3. **Overheal does nothing.** `AdjustCurrentHP` clamps to `MaxHP`, so `CombatTest`-style `Heal()` on a full-target returns 0 removed — correct, but the `DamageApplied`/`Heal` path has no `OnHealed` event. Not in spec; ask before adding.

## Spec-required but deliberately deferred (user approved deferral)

> [!info] These items are now tracked as a prioritized plan in [[13 - Backlog]] — this table remains the gap catalog, the backlog is the order of attack.

| Item | §  | Why deferred |
|---|---|---|
| **`ReactionRule` refactor** — explicit rule objects instead of `Element→Element` map | §19, §25, §26 | **done 2026-12-01** (`ReactionRule` + `ReactionRuleTable` SOs, `ProcessReaction` rewritten, `reactionMap`/`GetAuraTypeFromElement` deleted, live-verified) |
| **Transformed-aura transitions** (9 rows of §26 + 5 user-confirmed pairs) | §26 | **done 2026-12-01**: authored as rows of `Assets/Data/ReactionRules.asset` (27 rows) — see [[13 - Backlog]] item 1 for the row list; individual combos not yet re-tested one by one |
| ~~**Freeze action blocking via state**, not `if (isFrozen)`~~ | §30 | **implemented 2026-12-02** (code phase): `FreezeEffect : EffectInstance` owns the lock, one gate `Combatant.CanPerformAction()` consulted by `PlayerMovement` and the driver; `StatType.FreezeResistance` = boolean-like immunity stat; 2.5 s duration via the rule table. Scene verification pending behind the user's compile check → [[13 - Backlog]] item 2. Residual: `ReactionEffectHandler.TriggerFreezeEffect` (VFX spawner) still has no caller — housekeeping item 5 |
| **EC registry / carrier-count damage** | §29 | user: "отложить до сцены"; a static `activeCarriers` list already exists but is unused by damage |
| **ChainSystem** + shared cooldown | §37 | §37 explicitly forbids self-inventing: initiator damage, chain element, whether chain damage can react, death/leave behaviour |
| ~~**Per-element resistances as data** (5 named stats of §17)~~ | §17 | **done 2026-11-29**: 5 `StatType.*Resistance` stats, base 10% via `CombatStatsProfile`; DamageManager step 13 reads the target's stat (clamping per `CombatConstants.MAX/MIN_RESISTANCE` still not implemented) |

## Fixed 2026-11-29 (user: "Оба фикса", done before scene work)

- **Corrupted asset metadata** — 7 `.meta` files in `Assets/` were 59 bytes of NUL bytes (no GUID), producing 35 console errors: `Assets/Documentation.meta`, `Assets/Documentation/CombatSystemDocumentation.md.meta`, `Assets/Resources/Materials/AuraHighlightMaterial.mat.meta`, `Assets/Resources/Materials/README.txt.meta`, `Assets/Scripts/Combat/Examples.meta`, `Assets/Scripts/Combat/Testing.meta`, `Assets/Shaders/AuraHighlightShader.shader.meta`. Deleted them; Unity regenerated valid GUIDs. Underlying files were fine (UTF-8 Russian text) **except** `AuraHighlightMaterial.mat` which is 0 bytes — deleted, nothing references it in code. **Caveat: the material and the 7 meta files now have *new* GUIDs; any scene/prefab that referenced them by GUID points at nothing.** Grep found no `.unity`/`.prefab`/`.mat` with all-zero GUID references. The old empty `Examples/` and `Testing/` folders are leftovers of the earlier layout — actual code lives in `Test/`.
- **Expired auras silently blocked new applications** — `ProcessReaction` checked `auraType == None`; now `!IsActive()`.
- **§21 refresh on same-element status hits** — was a silent no-op; now `AuraTransition(currentAura.auraType, element, 5.0f)` keeps the type and replaces the duration. (Superseded 2026-12-01 by the same-element **rows** in the rule table — behaviour unchanged, location moved.)
- **Aura expiry polling** — `AuraController.Tick()` from `Combatant.Update()`, console log + `OnAuraRemoved` + `TriggerAuraChanged(None)`; required to observe aura duration in the test scene. → [[04 - Aura System]]

## Real bugs found while documenting (fix only with approval — behaviour changes)

> [!bug] `BurningEffect`, `ElectroChargedEffect`, `PyroMarkEffect` build a `DamageRequest` and **never send it** — 3 × `// TODO: Send to DamageManager`. Result: periodic damage silently deals 0, contradicting §29/§31/§36.

> [!bug] ~~`GetAuraTypeFromElement(Element.Anemo) == AuraType.Storm` in **both** `AuraController` and `ReactionSystem`~~ **fixed 2026-12-01** in the §19 refactor: `ReactionSystem`'s copy deleted (aura type now comes from the matched rule), `AuraController`'s returns `AuraType.None` for Anemo. Consequence: a raw Anemo status hit applies **no aura** — a spec gap (no Anemo AuraType in §19), logged as TODO SPEC in [[13 - Backlog]] item 1, not invented around.

> [!bug] `EffectContainer.Update()` can call `OnExpire()` twice (once from base `OnUpdate`, once from the expiry sweep). Safe today; will double-fire the Pyro Mark explosion the moment dead damage requests are wired.

> [!caution] Aura expiry uses `DateTime.Now` while effects use `Time.deltaTime` — editor pause and `Time.timeScale` desync the two.

> [!caution] `AbsorptionEffect` and `ReactionModifier`/`DamageModifier` are write-only: `GetDamageBonus()` and `DamageData.reactionModifiers` are never read by `DamageManager` (§33 bonus does nothing yet). `ReactionModifier` only exists because `DamageData` referenced a type that was missing — storage, no logic.

> [!note] `TargetingData.IsEnemy` treats **Neutral as enemy to both** sides — undocumented design choice, §5 never specifies Neutral behaviour.

> [!note] `Aura.reactionElement = default` for `AuraType.None` — `Element` has no `None` member, so the empty aura's element is `Element.Pyro` (enum value 0). Harmless while `auraType == None` guards every read, but never trust `reactionElement` without checking `auraType`.

## Housekeeping

- `Namespace.cs` — comments only, declares an unused `Elemental.Combat` namespace. Delete or use; it is confusing.
- `Effects/ReactionEffectHandler.cs` sits in a folder that sounds like the gameplay effect system; it is pure VFX and nobody calls it.
- `Beads/BeadLoadout.cs` — set-bonus methods are empty stubs (§44).
- Two stale docs inside the code tree: `Assets/Scripts/Combat/README.md` and `SYSTEM_IMPLEMENTATION_SUMMARY.md` claim things like "✅ Resistance and DEF calculations" and a working set-bonus system that are not true. This folder supersedes them — consider deleting them to avoid contradicting notes.

Related: [[00 - Home]], [[10 - Decision Log]]
