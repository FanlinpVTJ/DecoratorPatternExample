public abstract class DamageDecorator : DamageComponent
{
    protected DamageComponent _damageComponent;

    public DamageDecorator(DamageComponent component)
    {
        _damageComponent = component;
    }

    public override float GetDamage()
    {
        return ApplyModifier(_damageComponent.GetDamage());
    }

    public override void BuildReport(DamageCalculationReport report)
    {
        _damageComponent.BuildReport(report);

        float before = report.CurrentDamage;
        float after = ApplyModifier(before);
        report.AddStep(GetStepName(), before, after, GetStepDetails(before, after));
    }

    protected abstract float ApplyModifier(float currentDamage);
    protected abstract string GetStepName();
    protected abstract string GetStepDetails(float before, float after);
}
