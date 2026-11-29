# Elemental Combat System

This is a modular combat system for Unity 2D top-down roguelike games with elemental interactions.

## Core Components

### 1. Combatant System
- `Combatant`: Base class for all combat entities
- `PlayerCombatant`: Player-specific combatant
- `EnemyCombatant`: Enemy-specific combatant

### 2. Stats System
- `StatType`: Enum defining all stat types (HP, ATK, DEF, EM, CritChance, etc.)
- `StatContainer`: Manages base stats and modifiers
- `StatModifier`: Represents a modifier to a stat

### 3. Damage System
- `DamageData`: Defines the properties of an attack
- `DamageRequest`: Represents a specific damage event from source to target
- `DamageManager`: Central system for processing damage calculations
- `DamageModifier`: Modifiers that affect damage calculations
- `DamageAffix`: Elemental damage bonuses

### 4. Elemental System
- `Element`: Enum of elemental types (Pyro, Hydro, Electro, Anemo, Void)
- `Aura`: Represents an elemental aura on a target
- `AuraController`: Manages aura application and duration
- `AuraType`: Enum of aura types (including reaction auras like Burning, Storm, etc.)

### 5. Reaction System
- `ReactionSystem`: Handles elemental reaction logic
- `ReactionType`: Enum of reaction types (Vapor, Overload, Freeze, etc.)
- `ReactionResult`: Result of a reaction including effects and damage modifiers

### 6. Effect System
- `EffectContainer`: Component that manages effects on a combatant
- `EffectInstance`: Base class for all effects
- Specific effects like `PyroMarkEffect`, `BurningEffect`, `ElectroChargedEffect`, etc.

### 7. Bead System (Artifacts)
- `Bead`: Individual artifact piece
- `BeadGenerator`: Creates random beads
- `BeadLoadout`: Manages equipped beads
- Set bonuses for collecting multiple pieces of the same set

## Usage

1. Attach a `Combatant` component to any GameObject that should participate in combat
2. Configure base stats using the `StatContainer`
3. Use `DamageManager.ProcessDamageRequest()` to process attacks
4. Implement physics hit detection with `HitDetector` or similar components
5. Effects will automatically be managed by the `EffectContainer`

## Events

The system provides events for integrating with other systems:
- `DamageManager.OnDamageHit`: Fired when damage connects (even if 0 damage)
- `DamageManager.OnDamageApplied`: Fired when HP is actually reduced

## Extensibility

The system is designed to be extended:
- Add new `EffectInstance` subclasses for custom effects
- Add new `DamageAffix` types for custom damage bonuses
- Extend `ReactionSystem` with new elemental interactions
- Create new `Combatant` subclasses for specialized entity types