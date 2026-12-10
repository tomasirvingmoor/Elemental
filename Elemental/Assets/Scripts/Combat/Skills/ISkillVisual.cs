using UnityEngine;

namespace Combat.Skills
{
    // Sec. 11: the Visual part of a Skill - everything about how an action looks
    // and sounds, and NOTHING about damage, HP, reactions or stats (sec. 27).
    // A visual is created by the skill owner from the runtime definition and
    // launched by its behaviour when an action actually fires (sec. 29).
    public interface ISkillVisual
    {
        void Play(SkillVisualRequest request);
    }
}