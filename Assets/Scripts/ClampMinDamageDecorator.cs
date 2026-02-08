using UnityEngine;

public class ClampMinDamageDecorator : DamageDecorator
{
    private readonly float _minimumDamage;

    public ClampMinDamageDecorator(float minimumDamage, DamageComponent component) : base(component)
    {
        _minimumDamage = minimumDamage;
    }

    protected override float ApplyModifier(float currentDamage)
    {
        return Mathf.Max(currentDamage, _minimumDamage);
    }

    protected override string GetStepName()
    {
        return "Clamp minimum damage";
    }

    protected override string GetStepDetails(float before, float after)
    {
        return "min " + _minimumDamage.ToString("0.##");
    }
}
