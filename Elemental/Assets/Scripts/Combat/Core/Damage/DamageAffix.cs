public class DamageAffix
{
    public Element element;
    public float bonus;
    public string description;

    public DamageAffix(Element element, float bonus, string description = "")
    {
        this.element = element;
        this.bonus = bonus;
        this.description = description;
    }

    public bool AppliesTo(DamageData damageData)
    {
        return damageData.element == element;
    }
}