public class DamageModifier
{
    public float multiplier;
    public string description;

    public DamageModifier(float multiplier, string description = "")
    {
        this.multiplier = multiplier;
        this.description = description;
    }
}