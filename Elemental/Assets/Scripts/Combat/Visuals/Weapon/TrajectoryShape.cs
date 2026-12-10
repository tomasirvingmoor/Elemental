namespace Combat.Visuals.Weapon
{
    // Catalog of replayable trajectory shapes (Weapon_Animation_Prompt sec. 9-10).
    // Describes WHAT a trajectory does; WeaponAnimationController handles HOW it is
    // replayed. New shapes are added here without touching the replay code.
    public enum TrajectoryShape
    {
        Thrust,
        ArcSwing,
        CircularSwing,
        Spin,
        Custom
    }
}