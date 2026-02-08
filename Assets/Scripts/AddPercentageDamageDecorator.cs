public class AddPercentageDamageDecorator : DamageDecorator
{
    protected float _percentage;

    public AddPercentageDamageDecorator(float percentage, DamageComponent component) : base(component)
    {
        _percentage = percentage;
    }

    public override float GetDamage()
    {
        return (1 +_percentage) * base.GetDamage();
    }
}
