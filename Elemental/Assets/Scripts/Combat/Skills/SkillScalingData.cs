using System;
using System.Collections.Generic;
using UnityEngine;

namespace Combat.Skills
{
    // Sec. 12-14, 34: the ScalingData part of a Skill - a pure DATA entry
    // describing the parameters of one result an action can produce. Entries
    // never move characters, launch animation, find targets or apply damage
    // (sec. 13); the behaviour reads them and forms the outcome through the
    // EXISTING DamageData / DamageRequest types (sec. 14).
    //
    // No duplicate data types (sec. 34): element is the existing Element enum,
    // stat scaling reuses the existing Scaling struct. One entry per concrete
    // action; combo order stays with the behaviour (sec. 10), not here.
    [Serializable]
    public class SkillResultEntry
    {
        [Tooltip("ATK-style multipliers applied to the owner's stats.")]
        public List<Scaling> scalings = new List<Scaling>();

        [Tooltip("Element carried by this result.")]
        public Element element;

        [Tooltip("Whether this damage interacts with the aura system.")]
        public bool status;

        [Tooltip("Stamina cost charged before the action fires. 0 = free (sec. 26).")]
        public float staminaCost;

        [Tooltip("Flat bonus added on top of the scaled stats.")]
        public float additionalDamage;

        // Builds the runtime DamageData for the future DamageRequest (sec. 14):
        // fresh object every call - shared assets must stay immutable (sec. 33).
        public DamageData CreateDamageData()
        {
            var data = new DamageData(element, status, DamageSource.Skill);
            for (int i = 0; i < scalings.Count; i++)
                data.AddScaling(scalings[i].statType, scalings[i].multiplier);
            data.additionalDamage = additionalDamage;
            return data;
        }
    }

    // Fire-sword-shaped container (sec. 12, 26, 34): named slots for the four
    // current actions. A skill with a different action set (fireball, summon)
    // gets its own scaling-data type instead - sec. 40 prefers new data over
    // central-system changes, so nothing here pretends to be universal.
    [CreateAssetMenu(fileName = "SkillScalingData", menuName = "Combat/Skill Scaling Data")]
    public class SkillScalingData : ScriptableObject
    {
        public SkillResultEntry normal1;
        public SkillResultEntry normal2;
        public SkillResultEntry charged;
        public SkillResultEntry dodge;
    }
}