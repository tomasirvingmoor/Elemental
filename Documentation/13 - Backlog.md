---
title: Backlog
tags: [elemental-combat, backlog]
updated: 2026-12-01
---

# Backlog

Prioritized work list. This is the *plan of attack* — [[09 - Known Gaps and Deferred]] stays the catalog of gaps/bugs, [[10 - Decision Log]] the record of rulings. Ordered top-to-bottom; a `blocked` item lists what it waits on. Verified against code on 2026-12-01.

## 1. `ReactionRule` refactor (§19) — **DONE 2026-12-01** (code + table asset + scene wiring, live-verified)

`ReactionSystem` used to derive every reaction from `reactionMap[Aura.reactionElement][incomingElement]` (a nested `Element→Element→ReactionType` dict, old `ReactionSystem.cs:16`). §19 explicitly forbids computing all reactions from `ReactionElement + IncomingElement` alone: *"Измененные ауры могут иметь специальные правила. ReactionSystem должен использовать явные ReactionRules."*

**Why it matters now:** the transform table in §25–§26 (9 spec rows + 5 user-confirmed pairs, [[10 - Decision Log]] 2026-11-27) cannot be expressed as an `Element→Element` map, so it is the same task as "transformed-aura rules". The old switch handled only **first-order** reactions; every "modified aura + element" row fell through to no-reaction.

**Built** (architecture decided with user 2026-12-01 — **hybrid: SO table + factory code**):
- `Elements/ReactionRule.cs` — `[Serializable]` **data** row: `requiredAura` (AuraType), `incomingElement`, `reaction`, `changesAura`, `newAura`/`newAuraElement`/`newAuraDuration`, `damageMultiplier`, `effectDuration`. Kept a plain serializable class (not a ScriptableObject) so the table asset holds the list inline — one asset to create, matches §46 (config in assets, no runtime state).
- `Elements/ReactionRuleTable.cs` — ScriptableObject with `List<ReactionRule> rules` + `Find(auraType, incomingElement)` (first match wins) + `CreateAssetMenu("Combat/Reaction Rules Table")`. Rows are keyed on **AuraType + incoming Element**, never `reactionElement + Element` — the §19 violation is structurally gone.
- `Elements/ReactionSystem.cs` — rewritten. Holds a public `ReactionRuleTable rules` reference assigned at bootstrap (no hardcoded fallback: with no table it logs an error and returns `None` rather than inventing). `ProcessReaction` order: status guard → Void/Absorption guard (element-keyed per §23, needs an *active* aura) → `rules.Find(auraType, incoming)` → build `ReactionResult`. Damage modifier and aura transition come **from the row**; the factory `switch (rule.reaction)` attaches what cannot live in an asset (`BurningEffect` / `StormDamageEffect` / `ElectroChargedEffect` instances, the `OverloadExplosion.Detonate` delegate).
- `reactionMap`, `InitializeReactionMap` and `ReactionSystem.GetAuraTypeFromElement` are **deleted**. `AuraController.GetAuraTypeFromElement` keeps only the 3 legitimate mappings — **Anemo now returns `AuraType.None`** (§19 has no Anemo aura; Anemo creates auras only through reaction rows). No invented fresh-Anemo aura; the raw-apply overload is only reachable from LEGACY demo scripts.
- `Test/AuraDamageTestDriver.cs` — new `[SerializeField] ReactionRuleTable reactionRules`, null-checked and handed to `ReactionSystem.Instance.rules` in `Start()`, same pattern as the stat profiles.
- Headless Roslyn: **0 errors / 12 warnings** (was 11; the extra CS0649 is the same `[SerializeField]` false positive on `reactionRules`). 56 sources in the rsp.

**Asset + scene wiring (2026-12-01):** `Assets/Data/ReactionRules.asset` created via CLI `script eval` (27 rows exactly as listed below; `None+Void` intentionally has no row — the Absorption guard needs an active aura), assigned to the driver in the scene (YAML line 323), saved. Live Play-mode verification: fresh Pyro hit → 40 + Pyro aura 5 s → expiry log; Hydro aura + Pyro hit → `ReactionTriggered: Vapor`, **85 dmg** (100×0.9×1.5−50), aura → None. Editor compiling the new types (script eval resolved them) served as the compile gate. The 27 authored rows — §23 first-order on `requiredAura=None` for fresh applications: `None+Pyro/Hydro/Electro → apply own aura 5 s, no reaction` (a bare Anemo hit has **no row**: §19 has no Anemo aura, so it neither reacts nor leaves an aura — zero-invention option, logged as TODO SPEC). Two-aura first-order rows (§24 symmetry only matters where both auras exist): Pyro+Hydro / Hydro+Pyro → Vapor (×1.5, aura→None); Pyro+Electro / Electro+Pyro → Overload (aura→None); Hydro+Electro / Electro+Hydro → ElectroCharged (8 s effect, aura→None). Anemo-incoming rows: Hydro+Anemo → Freeze (8 s, Hydro); Pyro+Anemo → Burning (6 s, Pyro); Electro+Anemo → Storm (7 s, Electro) — the reverse "Anemo+X" spellings in §23 are unreachable (no Anemo aura). Same-element refresh rows: Pyro+Pyro, Hydro+Hydro, Electro+Electro → refresh 5 s (§21). Then §25–§26 (all as repeat rows: reaction fires again with its standard result, duration replaced, effect re-attached so `EffectContainer.AddEffect` refreshes it — this is what §25 "повторение той же реакции" and the user's 2026-11-27 "refresh (same reaction repeated)" mean): `Burning+Hydro→Vapor/None`, `Burning+Electro→Overload/Pyro`, `Burning+Anemo→Burning/Burning`, `Burning+Pyro→Burning/Burning`; `Storm+Pyro→Overload/None`, `Storm+Hydro→EC/Electro`, `Storm+Electro→Storm/Storm`, `Storm+Anemo→Storm/Storm`; `Freeze+Pyro→Vapor/Hydro`, `Freeze+Electro→EC/None`, `Freeze+Hydro→Freeze/Freeze (8s)`, `Freeze+Anemo→Freeze/Freeze (8s)` (user ruling 2026-11-27). **Unlisted pairs get no row → no reaction, aura untouched** (§25 forbids auto-derivation).


## 2. Freeze reaction — figure out the real implementation (§30, §26)

**Blocked on user decisions** — §26 ends with *"Если конкретный вариант поведения Freeze … потребуется уточнить, спросить пользователя, а не выдумывать."* and §30 references a mechanic the spec never defines. Do not invent; resolve the open questions below first, then it folds into item 1.

What "Freeze" is today vs what §30 demands:

| Aspect | Now | §30 requires |
|---|---|---|
| Aura | `AuraType.Freeze`, 8 s, `reactionElement=Hydro` (Freeze row of the rule table, `requiredAura=None`) | duration refresh on re-application — OK via §21 row, transformed rows now encoded in item 1 |
| Motion / attack / action lock | **nothing** — no code reads a frozen state anywhere | target cannot move, attack, or perform active actions |
| How the lock is built | — | *"через состояние/эффекты, а не через многочисленные `if (isFrozen)`"* → a state/effect, not scattered checks |
| Visual | `TriggerFreezeEffect` exists (`ReactionEffectHandler.cs:87`) but **no caller**; handler is never wired | applied freeze visual state |
| Immunity case | not represented | *"special Freeze resistance"*: aura still applies, visual still plays, but movement/attacks/actions allowed |

**Open questions for the user (answer before implementing):**
1. §30 *"специальное сопротивление Freeze"* — is this a new stat (`StatType.FreezeResistance`?), a per-combatant boolean, or an existing effect? The spec never defines its data model or where it is checked. **TODO SPEC.**
2. What exactly is an *"активное действие"* (active action) beyond move + attack — is there a dash/skill slot in the roguelike to gate?
3. Repeat `Freeze + Hydro` and `Freeze + Anemo`: §26 leaves these to user confirmation. They are currently authored as **Freeze-repeat rows** (reaction Freeze, Freeze aura refreshed to 8 s) per the user's 2026-11-27 ruling — confirm or change the numbers/values in the table asset.
4. Should the Freeze visual/effect be an `EffectInstance` (like Burning/Storm) so it drives the lock through `EffectContainer`, matching §30's "through state/effects" rule?

**Suggested implementation once answered:** a `FreezeEffect : EffectInstance` whose `OnAttach` blocks the target's action-state and `OnExpire/OnDetach` restores it; movement + attack consult that state (one authority), not `if (auraType==Freeze)` in each system. This also gives the immunity path a natural place to check §30's resistance. Wire `ReactionEffectHandler.TriggerFreezeEffect` from the reaction-applied path (or delete it — see housekeeping, [[09 - Known Gaps and Deferred]]).

## 3. Remaining deferred (§19-dependent, from [[09 - Known Gaps and Deferred]])

- **EC registry / carrier-count damage** (§29) — static `activeCarriers` exists, unused by damage.
- **Dead tick requests** (§29/§31/§36) — Burning / ElectroCharged / PyroMark build a `DamageRequest` and never send it → periodic damage is 0.
- **ChainSystem** (§37) — spec forbids self-inventing; needs user design input.

## 4. Real bugs to fix (behaviour-changing, needs sign-off) — see [[09]]

- ~~`GetAuraTypeFromElement(Anemo) == Storm` (in both `AuraController` and `ReactionSystem`) — raw Anemo mints a Storm aura.~~ **Fixed 2026-12-01 inside item 1** (ReactionSystem copy deleted; AuraController returns None → raw Anemo now applies no aura).
- Double `OnExpire()` in `EffectContainer.Update()` — will double-fire Pyro Mark once ticks are wired.
- Aura expiry uses `DateTime.Now`, effects use `Time.deltaTime` — pause/`timeScale` desync.

## 5. Housekeeping (low priority)

- `FindObjectOfType` cleanup in legacy `Demo/` + `Test/` (all 8 files marked **LEGACY** 2026-12-01 — not read unless asked, so these warnings are cosmetic; see [[12 - File Inventory]]).
- Resistance clamping via `CombatConstants.MAX/MIN_RESISTANCE` (§17) still unimplemented.
- Stale `README.md` / `SYSTEM_IMPLEMENTATION_SUMMARY.md` inside the code tree — superseded by this vault.

Related: [[05 - Reactions]], [[04 - Aura System]], [[06 - Effects]], [[09 - Known Gaps and Deferred]], [[10 - Decision Log]]
