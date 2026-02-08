public class DefaultDamageComponent : DamageComponent
{
    protected float _damage;

    public DefaultDamageComponent(float damage)
    {
        _damage = damage;
    }

    public override float GetDamage()
    {
        return _damage;
    }

    public override void BuildReport(DamageCalculationReport report)
    {
        report.AddStep("Base damage", 0f, _damage, "Start value");
    }
}
