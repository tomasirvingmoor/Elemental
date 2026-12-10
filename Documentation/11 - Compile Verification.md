---
title: Compile Verification
tags: [elemental-combat, tooling]
updated: 2026-12-02
---

# Compile Verification (without opening Unity)

Unity recompiles on focus, but waiting for the editor is slow. The project's own Roslyn can compile every Assets/*.cs headlessly — this is how the 0-error claim in [[00 - Home]] is produced.

## Recipe

```bash
# 1. reference assemblies (Unity 6)
U=/d/Unityfolder/6000.1.15f1/Editor/Data
{
  echo "-target:library"
  echo "-nowarn:1701,1702"
  echo "-out:$TEMP/combat_check.dll"
  for f in "$U/Managed/UnityEngine/"*.dll; do echo "-r:$f"; done
  echo "-r:$U/Managed/UnityEditor.dll"
  for f in "$U/NetStandard/ref/2.1.0/"*.dll; do echo "-r:$f"; done
  echo "-r:Library/ScriptAssemblies/UnityEngine.UI.dll"
  echo "-r:Library/ScriptAssemblies/Unity.TextMeshPro.dll"
  find Assets/Scripts/Combat -name '*.cs' -print
} > "$TEMP/combat_check.rsp"

# 2. run Roslyn from Unity's own SDK
"$U/NetCoreRuntime/dotnet.exe" "$U/DotNetSdkRoslyn/csc.dll" @"$TEMP/combat_check.rsp"
```

Current shape: **126 references, 58 source files** (movement phase 2026-12-02: +`Core/Stamina/StaminaSystem.cs`; `Elements/FreezeEffect.cs` 2026-12-02). 2026-11-29 (evening): added `Core/Stats/CombatStatsProfile.cs`; rsp list regenerated with `grep -v ... | find -name "*.cs"` — plain LF works for csc from an absolute path. 2026-11-29: added `Library/ScriptAssemblies/Unity.InputSystem.dll` (the new test driver uses the Input System) and `Test/AuraDamageTestDriver.cs`. 2026-12-01: added `Elements/ReactionRule.cs` + `Elements/ReactionRuleTable.cs` (§19 refactor); regenerated list written to `%TEMP%\combat_check_new.rsp` from the old header (`grep -v '\.cs"'`) + `find`-listed sources. The saved .rsp at `%TEMP%\combat_check.rsp` is UTF-8 with BOM and **CRLF** — after appending lines normalise: `sed -i 's/\r$//' f && sed -i 's/$/\r/'` (the new LF-only file compiled fine as-is).

## Last run — 2026-12-02 (Freeze §30 + movement/stamina)

> [!success] 0 errors, 12 warnings (identical set to before — 58 sources)
>
> rsp chain: `combat_check_new.rsp` (56) → `combat_freeze.rsp` (57) → `combat_move.rsp` (58), each regenerated as header (`grep -v '\.cs"'`) + fresh `find`. New `[SerializeField]` fields carry initializers, so no extra CS0649.

## Previous run — 2026-12-01 (ReactionRule refactor)

> [!success] 0 errors, 12 warnings
>
> The 11 previous warnings plus 1 × **CS0649** on `Test/AuraDamageTestDriver.cs:19` (`reactionRules`) — same `[SerializeField]` false positive. No new real warnings; the old AuraController/ReactionSystem code did not introduce any.

## Previous run — 2026-11-29 (stats profiles)

> [!success] 0 errors, 11 warnings
>
> The 7 baseline warnings plus 4 × **CS0649** on `Test/AuraDamageTestDriver.cs` `[SerializeField]` fields (`player`, `enemy`, `playerProfile`, `enemyProfile`) — Roslyn outside Unity cannot see that they are assigned by the inspector, so it warns they "will always have its default value". Unity itself reports neither. No action needed.

## Previous run — 2026-11-29 (scene driver)

> [!success] 0 errors, 9 warnings
>
> The 7 baseline warnings (previous run) plus 2 × **CS0649** on `Test/AuraDamageTestDriver.cs:8,9` — Roslyn outside Unity cannot see that `[SerializeField]` fields are assigned by the inspector, so it warns they "could be null". Unity itself reports neither. No action needed.

## Previous run — 2026-11-28

> [!success] 0 errors, 7 warnings
>
> | Count | Code | Meaning | Where |
> |---|---|---|---|
> | 1 | CS0108 | AuraParticleSystem.particleSystem hides Component.particleSystem (use new or rename) | Visuals/AuraParticleSystem.cs:19 |
> | 6 | CS0618 | FindObjectOfType deprecated (also a §3/§50 design violation) | Demo/SimpleCombatTest.cs:13,18; Demo/PlayerController.cs:61; Test/CombatTestManager.cs:33,38; UI/HealthBar.cs:21 |

Warnings went 9 → 7 on 2026-11-27 when DamageManager was rewritten (removed two unused locals, CS0219).

## Gotchas

- **Duplicate class = CS0101**, because the whole combat system lives in the **global namespace** (see [[01 - Architecture]] and the dead Namespace.cs).
- Unity 6 renamed Rigidbody2D.velocity → linearVelocity; old code compiles only if already migrated.
- Editor/ scripts compile here only because UnityEditor.dll is referenced; they still need Editor/ folder placement to be accepted by Unity.
- A green Roslyn run ≠ Unity green: .meta/serialization issues and missing scene references only show up in the editor.

Related: [[12 - File Inventory]]
