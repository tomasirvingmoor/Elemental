using System.Collections.Generic;
using UnityEngine;
using Combat.Visuals.Weapon;

namespace Combat.Skills.FireSword
{
    // Stage D bridge (sec. 8): the wiring owner of a character's skill system.
    // Builds the container/resolver, equips the fire sword into the Weapon slot,
    // attaches the behaviour's visual to the existing WeaponAnimationController,
    // and exposes ONE use channel - everything else (which actions exist, what
    // Quick/Hold mean) belongs to the equipped skill's behaviour (sec. 9, 26).
    public class SkillInput : MonoBehaviour
    {
        [SerializeField] private WeaponAnimationController weaponVisual;
        [SerializeField] private StaminaSystem stamina;
        [SerializeField] private SkillPointSystem skillPoints;
        [SerializeField] private PlayerFacing playerFacing;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private SkillDefinition weaponSkill;
        [SerializeField] private FireSwordBehaviourFactory fireSwordFactory;

        public SkillContainer Container { get; private set; }
        public SkillResolver Resolver { get; private set; }

        private void Awake()
        {
            if (weaponVisual == null)
                weaponVisual = GetComponentInChildren<WeaponAnimationController>();
            if (stamina == null)
                stamina = GetComponent<StaminaSystem>();
            if (skillPoints == null)
                skillPoints = GetComponent<SkillPointSystem>();
            if (playerFacing == null)
                playerFacing = GetComponent<PlayerFacing>();
            if (playerMovement == null)
                playerMovement = GetComponent<PlayerMovement>();

            if (weaponSkill == null && fireSwordFactory != null)
            {
                weaponSkill = ScriptableObject.CreateInstance<SkillDefinition>();
                weaponSkill.skillName = "Fire Sword";
                weaponSkill.skillType = SkillType.Weapon;
                weaponSkill.behaviourFactory = fireSwordFactory;
            }

            Container = new SkillContainer();
            Resolver = new SkillResolver(Container);
            Container.SetSkill(SkillSlotType.Weapon, weaponSkill);

            // Test scaffolding (user request 2026-12-10): the three SP test
            // skills live here so the container exists first; production wiring
            // will equip real skills instead of this call.
            Combat.Skills.Test.TestSkillPointLoader.Equip(this);

            var runtime = Container.GetRuntimeSkill(SkillSlotType.Weapon);
            if (runtime?.Behaviour is FireSwordBehaviour fireSword)
                fireSword.visual = new TrajectoryWeaponVisual(weaponVisual);
            else
                Debug.LogError($"{name}: weapon skill produced no FireSwordBehaviour - attacks will not work.", this);
        }

        // Sec. 8/31: builds the per-use context from the existing sources; the
        // resolver decides nothing about usability itself (user ruling).
        public SkillUseContext BuildContext(SkillActivationKind kind)
        {
            return SkillUseContext.Create(
                kind,
                playerFacing != null ? playerFacing.FacingDirection : Vector2.right,
                playerMovement != null && playerMovement.IsDodging,
                playerMovement != null ? playerMovement.RollDirection : Vector2.zero,
                stamina,
                skillPoints,
                GetComponent<Combatant>());
        }

        // Press/release/tick channels for the input layer. Hold dispatch only
        // touches the equipped skill (resolver contract), so overrides keep acting
        // on discrete activations (sec. 20-21). A press NEVER releases - release
        // alone fires SkillActivationKind.Release into the resolver.
        //
        // Once the charged attack has auto-launched this press is spent: the
        // following release does NOTHING (user bug report 2026-12-10 - a normal
        // attack after the charged one must never happen). The flag clears on
        // the next UsePress.

        private readonly List<(SkillSlotType slot, float elapsed)> holds = new List<(SkillSlotType, float)>();
        private readonly HashSet<SkillSlotType> chargedPressSpent = new HashSet<SkillSlotType>();

        public void UsePress(SkillSlotType slot)
        {
            // Fresh charge attempt for skills that track one (user ruling
            // 2026-12-08: hold auto-launches exactly once per press).
            Container.GetRuntimeSkill(slot)?.Behaviour?.BeginPress();
            chargedPressSpent.Remove(slot);
            holds.Clear();
            holds.Add((slot, 0f));
        }

        public void TickHold(SkillSlotType slot)
        {
            for (int i = 0; i < holds.Count; i++)
            {
                var h = holds[i];
                if (h.slot != slot) continue;
                float elapsed = h.elapsed + Time.deltaTime;
                holds[i] = (slot, elapsed);
                var result = Resolver.HoldTimePassed(slot, elapsed, BuildContext(SkillActivationKind.Hold));
                if (result.Status == SkillExecutionStatus.Executed ||
                    result.Status == SkillExecutionStatus.OverrideExecuted)
                    chargedPressSpent.Add(slot);
            }
        }

        public void UseRelease(SkillSlotType slot)
        {
            bool pressAlreadySpent = chargedPressSpent.Contains(slot);
            holds.Clear();
            chargedPressSpent.Remove(slot);
            if (pressAlreadySpent)
                return;
            Resolver.Use(slot, SkillActivationKind.Release, BuildContext(SkillActivationKind.Release));
        }
    }
}