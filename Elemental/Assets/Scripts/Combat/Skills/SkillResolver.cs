using System;

namespace Combat.Skills
{
    // What the resolver does with a resolved use (sec. 23: keep it extensible -
    // future variants may target slot groups, several uses, or a time window).
    public enum SkillOverrideScope
    {
        SingleSlot,
        SlotGroup
    }

    // One temporary replacement rule (sec. 19-21): while active and matching, the
    // RESOLVER executes the override action instead of the equipped skill. The
    // container is never touched - the equipped definition stays in place. The
    // runtime override instance is cached here: one resolver owns these rules, so
    // the override keeps its own behaviour state between activations without any
    // asset mutation (sec. 33).
    public class TemporaryOverride
    {
        public readonly int Id;
        public readonly Skill RuntimeInstance;
        public readonly SkillActivationKind Activation;

        private readonly SkillOverrideScope scope;
        private readonly SkillSlotType singleSlot;
        private readonly SkillSlotType[] groupSlots;
        private readonly int maxUses;
        private int usesLeft;

        internal TemporaryOverride(int id, Skill runtimeInstance, SkillActivationKind activation,
            SkillOverrideScope scope, SkillSlotType singleSlot, SkillSlotType[] groupSlots, int maxUses)
        {
            Id = id;
            RuntimeInstance = runtimeInstance;
            Activation = activation;
            this.scope = scope;
            this.singleSlot = singleSlot;
            this.groupSlots = groupSlots ?? new SkillSlotType[0];
            this.maxUses = Math.Max(1, maxUses);
            this.usesLeft = this.maxUses;
        }

        internal bool Matches(SkillSlotType slot)
        {
            if (scope == SkillOverrideScope.SingleSlot)
                return slot == singleSlot;

            for (int i = 0; i < groupSlots.Length; i++)
            {
                if (groupSlots[i] == slot)
                    return true;
            }
            return false;
        }

        // Consumes one use; the override expires when the last use is taken
        // (sec. 19: after the temporary action runs, the slot falls back to the
        // equipped skill automatically).
        internal bool Consume()
        {
            usesLeft--;
            return usesLeft <= 0;
        }
    }

    // Sec. 18-21: the layer between "use a slot" and "execute the skill". Its ONE
    // job is resolution: an active override wins over the container, otherwise the
    // container's runtime skill is the target. Whether the target MAY run is
    // decided exclusively by Skill/TryUse -> Behaviour.CanExecute (user ruling
    // 2026-12-10) - the resolver never checks cooldown/stamina/state itself, and
    // a rejected execution consumes nothing (overrides survive refusals).
    public class SkillResolver
    {
        private readonly SkillContainer container;
        private readonly System.Collections.Generic.List<TemporaryOverride> overrides =
            new System.Collections.Generic.List<TemporaryOverride>();
        private int nextId = 1;

        public SkillResolver(SkillContainer container)
        {
            this.container = container ?? throw new ArgumentNullException(nameof(container));
        }

        // Raised when an override is added or consumed, so owners can react.
        public event Action<SkillSlotType, TemporaryOverride> OnOverrideAdded;
        public event Action<int> OnOverrideConsumed;

        // Registers a definition as a temporary override. The resolver caches a
        // dedicated runtime instance (its own factory-created Skill) so the
        // override keeps behaviour state between activations and the shared
        // definition asset / container are never touched (sec. 21, 33).
        // Returns a NEW id per registration; the caller keeps it for Remove.
        public int AddOverride(SkillDefinition overrideSkill, SkillActivationKind activation,
            SkillOverrideScope scope, SkillSlotType slot, int uses)
        {
            if (overrideSkill == null)
                throw new ArgumentException("Override skill must not be null.", nameof(overrideSkill));
            if (scope != SkillOverrideScope.SingleSlot && scope != SkillOverrideScope.SlotGroup)
                throw new ArgumentOutOfRangeException(nameof(scope));

            var rule = new TemporaryOverride(nextId++, Skill.CreateFromDefinition(overrideSkill),
                activation, scope, slot, null, uses);
            overrides.Add(rule);
            OnOverrideAdded?.Invoke(slot, rule);
            return rule.Id;
        }

        public int AddGroupOverride(SkillDefinition overrideSkill, SkillActivationKind activation,
            SkillSlotType[] slots, int uses)
        {
            if (overrideSkill == null)
                throw new ArgumentException("Override skill must not be null.", nameof(overrideSkill));
            if (slots == null || slots.Length == 0)
                throw new ArgumentException("Slot group must not be empty.", nameof(slots));

            var rule = new TemporaryOverride(nextId++, Skill.CreateFromDefinition(overrideSkill),
                activation, SkillOverrideScope.SlotGroup, slots[0], slots, uses);
            overrides.Add(rule);
            OnOverrideAdded?.Invoke(slots[0], rule);
            return rule.Id;
        }

        public void RemoveOverride(int id)
        {
            overrides.RemoveAll(o => o.Id == id);
        }

        public void ClearOverrides()
        {
            overrides.Clear();
        }

        // Resolve + execute in one call (the input layer's entry point). Order:
        //   1. find a matching, non-expired override -> execute its skill's action;
        //      on success consume it (expiry after the last use). A rejection here
        //      leaves the override intact.
        //   2. no override -> execute the container's runtime skill for the slot.
        // Never mutates the container (sec. 21).
        public SkillExecutionResult Use(SkillSlotType slot, SkillActivationKind kind, SkillUseContext context)
        {
            for (int i = 0; i < overrides.Count; i++)
            {
                var o = overrides[i];
                if (o.Activation == kind && o.Matches(slot))
                {
                    var result = o.RuntimeInstance.TryUse(kind, context);
                    if (result.Status == SkillExecutionStatus.Rejected ||
                        result.Status == SkillExecutionStatus.NothingToExecute)
                        continue; // refusal/expiry-free: try other rules, then the skill

                    if (o.Consume())
                        overrides.RemoveAt(i);
                    OnOverrideConsumed?.Invoke(o.Id);
                    return SkillExecutionResult.FromOverride();
                }
            }

            var skill = container.GetRuntimeSkill(slot);
            return skill != null ? skill.TryUse(kind, context) : SkillExecutionResult.Nothing();
        }

        // Hold-channel dispatch for behaviours that auto-launch (fire sword's
        // charged attack): only the EQUIPPED skill holds anything today; overrides
        // act on discrete activations. Kept separate so stage D wiring stays thin.
        public SkillExecutionResult HoldTimePassed(SkillSlotType slot, float elapsed, SkillUseContext context)
        {
            var skill = container.GetRuntimeSkill(slot);
            if (skill == null || skill.Behaviour == null)
                return SkillExecutionResult.Nothing();
            if (skill.Behaviour.HoldThreshold <= 0f || elapsed < skill.Behaviour.HoldThreshold)
                return SkillExecutionResult.Nothing();
            return skill.Behaviour.HoldTimePassed(skill, context);
        }
    }
}