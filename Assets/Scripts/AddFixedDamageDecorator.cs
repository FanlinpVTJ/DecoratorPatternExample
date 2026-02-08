public class AddFixedDamageDecorator : DamageDecorator
{
    protected float _addDamage;

    public AddFixedDamageDecorator(float damage, DamageComponent component) : base(component)
    {
        _addDamage = damage;

    }

    protected override float ApplyModifier(float currentDamage)
    {
        return currentDamage + _addDamage;
    }

    protected override string GetStepName()
    {
        return "Add fixed damage";
    }

    protected override string GetStepDetails(float before, float after)
    {
        return "+" + _addDamage.ToString("0.##");
    }
}
