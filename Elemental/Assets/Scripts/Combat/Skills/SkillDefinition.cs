using UnityEngine;

namespace Combat.Skills
{
    // Skill_Conteiner_Prompt sec. 33: configuration asset ONLY - no mutable
    // per-character state here (combo index, cooldown, temporary state belong to
    // the runtime Skill instance, never to this asset). The definition links all
    // three parts of the skill model (sec. 1, 11): scaling data, the behaviour
    // factory, and - stage D onward - the component owner supplies at scene level.
    [CreateAssetMenu(fileName = "SkillDefinition", menuName = "Combat/Skill Definition")]
    public class SkillDefinition : ScriptableObject
    {
        public string skillName;
        public SkillType skillType;

        // Result parameters per action (sec. 12-14, 34). Pure data; null is
        // tolerated until a skill needs damage results.
        public SkillScalingData scalingData;

        // Stateless factory asked by the container to create a runtime Skill
        // for each character (plan ruling 2026-12-10). Null is tolerated: the
        // runtime Skill then has no Behaviour and reports NothingToExecute.
        public SkillBehaviourFactory behaviourFactory;
    }
}