using UnityEngine;

namespace Combat.Skills
{
    // Services a behaviour may need at use time. Built by the CALLER (the input
    // layer) on each activation - the behaviour never resolves GameObjects or
    // singletons itself, which keeps it testable and free of Awake-order issues
    // (plan ruling 2026-12-10). Null = that service is unavailable for this call.
    public class SkillUseContext
    {
        public readonly SkillActivationKind Activation;

        // Locked direction source for normal/charged actions: PlayerFacing's
        // facing at the moment of use (sec. 31).
        public Vector2 Direction;

        // True while the character is rolling; RollDirection is then the locked
        // roll direction the dodge action must use (sec. 31).
        public bool IsDodging;
        public Vector2 RollDirection;

        // Existing stamina resource (sec. 30) - behaviours request consumption
        // through TryConsumeStamina; StaminaSystem stays independent of skills.
        public StaminaSystem Stamina;

        // Skill points resource (user request 2026-12-10, analogy to Stamina) -
        // behaviours request consumption through TryConsumeSkillPoints;
        // SkillPointSystem stays independent of skills, same as StaminaSystem.
        public SkillPointSystem SkillPoints;

        // The character owning the container - future hitbox/DamageRequest work
        // attaches requests to it via DamageManager (sec. 14). Not used yet.
        public Combatant Owner;

        private SkillUseContext(SkillActivationKind activation)
        {
            Activation = activation;
        }

        public static SkillUseContext Create(
            SkillActivationKind activation,
            Vector2 direction,
            bool isDodging,
            Vector2 rollDirection,
            StaminaSystem stamina,
            SkillPointSystem skillPoints,
            Combatant owner)
        {
            return new SkillUseContext(activation)
            {
                Direction = direction,
                IsDodging = isDodging,
                RollDirection = rollDirection,
                Stamina = stamina,
                SkillPoints = skillPoints,
                Owner = owner
            };
        }
    }
}