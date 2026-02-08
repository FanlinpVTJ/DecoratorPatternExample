public abstract class DamageDecorator : DamageComponent
{
    protected DamageComponent _damageComponent;

    public DamageDecorator(DamageComponent component)
    {
        _damageComponent = component;
    }

    public override float GetDamage()
    {
        return _damageComponent.GetDamage();
    }
}
