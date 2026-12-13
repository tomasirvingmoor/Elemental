using UnityEngine;

namespace Combat.Skills.Test
{
    // Sec. 38 TEST ONLY: the temporary action behind the TemporaryHydroWeaponStrike
    // override. Deliberately minimal - one Release activation launches and ends
    // with Ok(); combo/charge/stamina logic belongs to real skills, never here.
    public class TemporaryHydroWeaponStrikeBehaviour : SkillBehaviour
    {
        public override SkillExecutionResult TryUse(Skill skill, SkillActivationKind kind, SkillUseContext context)
        {
            if (kind != SkillActivationKind.Release)
                return SkillExecutionResult.Nothing();

            Launch(skill, kind);
            return SkillExecutionResult.Ok();
        }
    }

    // Sec. 38 TEST ONLY factory asset: creates the strike behaviour per runtime
    // instance (same stateless pattern as FireSwordBehaviourFactory).
    [CreateAssetMenu(fileName = "TemporaryHydroWeaponStrikeFactory", menuName = "Combat/Skill Temporary Hydro Weapon Strike Factory")]
    public sealed class TemporaryHydroWeaponStrikeFactory : SkillBehaviourFactory
    {
        public override SkillBehaviour Create() => new TemporaryHydroWeaponStrikeBehaviour();
    }
}
