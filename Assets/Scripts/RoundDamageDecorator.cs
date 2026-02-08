using UnityEngine;

public class RoundDamageDecorator : DamageDecorator
{
    private readonly int _digitsAfterPoint;

    public RoundDamageDecorator(int digitsAfterPoint, DamageComponent component) : base(component)
    {
        _digitsAfterPoint = Mathf.Max(0, digitsAfterPoint);
    }

    protected override float ApplyModifier(float currentDamage)
    {
        return (float)System.Math.Round(currentDamage, _digitsAfterPoint);
    }

    protected override string GetStepName()
    {
        return "Round damage";
    }

    protected override string GetStepDetails(float before, float after)
    {
        return "digits " + _digitsAfterPoint;
    }
}
