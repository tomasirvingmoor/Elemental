using UnityEngine;
using Combat.Skills.FireSword;

namespace Combat.Skills.Test
{
    // Built by the user request 2026-12-10 («создай 3 тестовых скилла, которые
    // тратят 25/50/75 sp»): the SP-cost part of a test skill. Per the §40
    // principle a differently-shaped skill gets its own scaling-data type
    // instead of forcing generality into SkillScalingData - a single Release
    // activation carrying one SkillPoint cost, no normal/charged/dodge slots.
    [CreateAssetMenu(fileName = "SkillPointCostScalingData", menuName = "Combat/Skill Point Cost Scaling Data")]
    public sealed class SkillPointCostScalingData : SkillScalingData
    {
        [Tooltip("Skill points charged before the action fires. 0 = free.")]
        public float skillPointCost;
    }

    // The test skill's behaviour (§9: the behaviour decides activation meaning):
    // any Release spends its configured SP cost through the context's
    // SkillPointSystem and launches; a refusal consumes nothing and rejects
    // with NotEnoughSkillPoints (resolver contract §19: refusals never consume
    // an override and carry no state).
    public class TestSkillBehaviour : SkillBehaviour
    {
        public override SkillExecutionResult TryUse(Skill skill, SkillActivationKind kind, SkillUseContext context)
        {
            if (kind != SkillActivationKind.Release)
                return SkillExecutionResult.Nothing();

            var costData = skill.Definition != null ? skill.Definition.scalingData as SkillPointCostScalingData : null;
            float cost = costData != null ? costData.skillPointCost : 0f;

            if (cost > 0f)
            {
                if (context == null || context.SkillPoints == null ||
                    !context.SkillPoints.TryConsumeSkillPoints(cost))
                    return SkillExecutionResult.Reject(SkillRejectionReason.NotEnoughSkillPoints);
            }

            Launch(skill, kind);
            return SkillExecutionResult.Ok();
        }
    }

    // Stateless factory (mirrors the FireSword/temporary-hydro pattern): each
    // container equipping a definition gets its own runtime instance (§33).
    [CreateAssetMenu(fileName = "TestSkillBehaviourFactory", menuName = "Combat/Test Skill Behaviour Factory")]
    public sealed class TestSkillBehaviourFactory : SkillBehaviourFactory
    {
        public override SkillBehaviour Create() => new TestSkillBehaviour();
    }

    // Equips the three test definitions (25/50/75 SP) into Elemental1/2/3.
    // Test-only, user request 2026-12-10; the digit keys 1/2/3 already
    // activate these slots through SkillInput's press/release channels.
    // Definitions are created at runtime rather than as .asset files because
    // this is test scaffolding, not shipped content (same pattern as the §38
    // temporary definition).
    //
    // Equipping is an explicit method, not Awake: the container is created in
    // SkillInput.Awake and Unity's Awake order between components is
    // undefined, so the loader must be called by its owner (SkillInput).
    public static class TestSkillPointLoader
    {
        private const string SkillNamePrefix = "TestSkillPoint";
        private static readonly float[] Costs = { 25f, 50f, 75f };

        public static void Equip(SkillInput skillInput)
        {
            if (skillInput == null || skillInput.Container == null)
                return;

            var factory = ScriptableObject.CreateInstance<TestSkillBehaviourFactory>();
            var slots = new[]
            {
                SkillSlotType.Elemental1,
                SkillSlotType.Elemental2,
                SkillSlotType.Elemental3
            };

            for (int i = 0; i < slots.Length; i++)
            {
                var costData = ScriptableObject.CreateInstance<SkillPointCostScalingData>();
                costData.skillPointCost = Costs[i];

                var definition = ScriptableObject.CreateInstance<SkillDefinition>();
                definition.skillName = SkillNamePrefix + (i + 1);
                definition.skillType = SkillType.Elemental;
                definition.scalingData = costData;
                definition.behaviourFactory = factory;

                skillInput.Container.SetSkill(slots[i], definition);
            }
        }
    }
}