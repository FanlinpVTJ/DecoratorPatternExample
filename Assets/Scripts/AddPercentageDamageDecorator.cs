public class AddPercentageDamageDecorator : DamageDecorator
{
    protected float _percentage;

    public AddPercentageDamageDecorator(float percentage, DamageComponent component) : base(component)
    {
        _percentage = percentage;
    }

    protected override float ApplyModifier(float currentDamage)
    {
        return (1 + _percentage) * currentDamage;
    }

    protected override string GetStepName()
    {
        return "Add percentage damage";
    }

    protected override string GetStepDetails(float before, float after)
    {
        return "x" + (1 + _percentage).ToString("0.##");
    }
}
