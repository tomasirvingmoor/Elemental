using UnityEngine;

namespace Combat.Skills
{
    // Creates the runtime behaviour instance for a definition (plan ruling
    // 2026-12-10). ScriptableObject asset, stateless: adding a new skill means a
    // new factory + behaviour class pair, never changes to core systems (sec. 40).
    public abstract class SkillBehaviourFactory : ScriptableObject
    {
        public abstract SkillBehaviour Create();
    }

    // Unity cannot place [CreateAssetMenu] on an abstract class (CS0592). This
    // minimal concrete asset lets designers create the asset from the menu and
    // then derive a real factory from it in code; Create() returns null until
    // a subclass overrides it (a runtime Skill with no Behaviour reports
    // NothingToExecute - same contract as a definition without a factory).
    [CreateAssetMenu(fileName = "SkillBehaviourFactory", menuName = "Combat/Skill Behaviour Factory")]
    public sealed class NullSkillBehaviourFactory : SkillBehaviourFactory
    {
        public override SkillBehaviour Create() => null;
    }
}