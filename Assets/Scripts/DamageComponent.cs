public abstract class DamageComponent
{
    public abstract float GetDamage();

    public virtual void BuildReport(DamageCalculationReport report)
    {
        float finalDamage = GetDamage();
        report.AddStep("Final damage", finalDamage, finalDamage, "Read final value");
    }

    public DamageCalculationReport CreateReport()
    {
        DamageCalculationReport report = new DamageCalculationReport();
        BuildReport(report);
        return report;
    }
}
