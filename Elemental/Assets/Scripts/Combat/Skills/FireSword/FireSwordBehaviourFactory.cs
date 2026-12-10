using UnityEngine;

namespace Combat.Skills.FireSword
{
    // Stateless factory asset (sec. 33, plan ruling 2026-12-10): each runtime
    // Skill instance gets its OWN FireSwordBehaviour from Create(), so combo and
    // charge state never leak between characters sharing this definition (§10).
    [CreateAssetMenu(fileName = "FireSwordBehaviourFactory", menuName = "Combat/Skill Fire Sword Factory")]
    public sealed class FireSwordBehaviourFactory : SkillBehaviourFactory
    {
        public override SkillBehaviour Create() => new FireSwordBehaviour();
    }
}