public class StatModifier
{
    public StatType statType;
    public float value;
    public object source; // What applied this modifier
    public string description; // Optional description for debugging

    public StatModifier(StatType statType, float value, object source, string description = "")
    {
        this.statType = statType;
        this.value = value;
        this.source = source;
        this.description = description;
    }
}