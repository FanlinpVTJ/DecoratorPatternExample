public class AddFixedDamageDecorator : DamageDecorator
{
    protected float _addDamage;

    public AddFixedDamageDecorator(float damage, DamageComponent component) : base(component)
    {
        _addDamage = damage;

    }

    public override float GetDamage()
    {
        return _addDamage + base.GetDamage();
    }
}
