---
title: Aura System
tags: [elemental-combat, aura]
updated: 2026-12-01
---

# Aura System (§19–§21)

## `AuraType` — 7 values, and that is the whole list

`None, Pyro, Hydro, Electro, Freeze, Burning, Storm`

> [!warning] There is no `Vapor`, `Overload` or `ElectroCharged` aura type
> §26 writes lines like "Burning + Hydro: **Vapor Aura** -> None". Per the user's ruling (2026-11-27) the format means:
>
> `reaction name`  `[resulting aura exists?]`  `->`  `new ReactionElement`
>
> First-order product reactions (**Vapor, ElectroCharged, Overload**) leave **no aura** — `AuraType.None`. Sustained reactions (**Freeze, Burning, Storm**) do keep an aura.

## `Aura` (`Elements/Aura.cs`)

`auraType`, `reactionElement`, `duration`, `appliedTime` (`DateTime.Now`) + `IsActive()`, `GetRemainingTime()`, `Refresh(newDuration)`.

`reactionElement` carries the "elemental identity" of a transformed aura (§19): Burning → Pyro, Storm → Electro, Freeze → Hydro.

> [!caution] Timer source
> Expiry uses wall-clock `DateTime.Now`, while `EffectContainer` ticks with `Time.deltaTime`. Pausing the editor (or `Time.timeScale = 0`) advances auras but not effects. Flagged in [[09 - Known Gaps and Deferred]].

## Expiry polling — added 2026-11-29

`AuraController.Tick()` is called every frame from `Combatant.Update()`. When the aura has a type but `IsActive()` is false (time up), it clears the aura, logs `[Aura] <name>: <element> aura expired` and fires `OnAuraRemoved` + `TriggerAuraChanged(None)`. Before this fix expiry was only noticed by the next damage hit, and `ProcessReaction` keyed on `auraType == None` — an **expired** aura silently blocked new applications.

## §21 same-element refresh — added 2026-11-29

`ReactionSystem.ProcessReaction` now (a) checks `IsActive()` instead of `auraType == None`, and (b) on a same-element status hit against an active aura returns `AuraTransition(currentAura.auraType, element, 5.0f)` — duration **replaces**, no sum/max (§21), and the aura **type is preserved** (Hydro onto a Freeze aura stays Freeze). Previously this case fell through with `auraTransition == null`: no refresh at all.

## `AuraController` — single source of truth (§20)

Public surface: `ApplyAura(Element, float)`, `ApplyAura(AuraType, Element, float)`, `RemoveAura()`, `HasAura()`, `GetCurrentAura()`, `GetAuraType()`, events `OnAuraApplied` / `OnAuraRemoved` (`Action<Element>`).

Rules honoured:
- **One aura at a time** (§19) — a single `currentAura` field, never a collection.
- **Duration replaces, never adds** (§21) — same element ⇒ `Refresh(duration)`; 2s remaining + 5s incoming ⇒ 5s. No `+`, no `Mathf.Max`.
- **No mutation before the calculation finishes** (§20) — `DamageManager` reads the aura at step 5, calculates, and only then applies `auraTransition` at step 19.

> [!warning] Fixed 2026-12-01: `GetAuraTypeFromElement(Element.Anemo)` returned `AuraType.Storm`
> Both `AuraController` and `ReactionSystem` used to map a *raw* Anemo status hit straight onto `AuraType.Storm` — but §23 defines `Storm = Electro + Anemo`, never bare Anemo. The `ReactionSystem` copy is deleted (reactions now come from explicit rules, see [[05 - Reactions]]); `AuraController`'s returns `AuraType.None`. A raw Anemo status hit on a target with no aura therefore leaves **no aura** — §19 has no Anemo `AuraType`, and no replacement was invented (logged as a spec gap, [[13 - Backlog]] item 1). Note that the `ApplyAura(Element, float)` overload is only called by LEGACY demo scripts; the live path is `DamageManager` → `ApplyAura(AuraType, Element, float)`.

## Transformed-aura interactions (§25–§26)

The spec's explicit table:

| Combo | Result |
|---|---|
| Burning + Hydro | Vapor → **None** |
| Burning + Electro | Overload → **Pyro** |
| Burning + Anemo | Burning → **Burning** (refresh) |
| Storm + Pyro | Overload → **None** |
| Storm + Hydro | Electro-Charged → **Electro** |
| Storm + Electro | Storm → **Storm** |
| Storm + Anemo | Storm → **Storm** |
| Freeze + Pyro | Vapor → **Hydro** |
| Freeze + Electro | Electro-Charged → **None** |

User-confirmed additions (2026-11-27) for pairs the spec does not list:
- Hydro + Freeze → **Freeze refreshed**; Anemo + Freeze → **Freeze refreshed**
- Pyro + Burning → **Burning refreshed**; Anemo + Burning → **Burning refreshed**
- normal `Electro` aura + Pyro → **Overload**, aura removed

Why still not live: the §19 refactor made the code able to express these rows (explicit `ReactionRuleTable`, keyed on AuraType — see [[05 - Reactions]]), but **the table asset with the rows is not authored yet** (scene step, [[13 - Backlog]] item 1). Until the rows exist *no combo reacts at all* (first-order included) — the zero-invention behaviour §25 demands.

Related: [[05 - Reactions]], [[10 - Decision Log]]
