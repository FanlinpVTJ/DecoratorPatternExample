using UnityEngine;

public class PlayerDamageController : MonoBehaviour
{
    [SerializeField]
    private float _startDamage;

    private DamageComponent _damageComponent;

    private void Awake()
    {
        ResetDamage();
    }

    public float GetDamageValue() 
    {
        return _damageComponent.GetDamage();
    }

    public void AddFixedDamage(float damage)
    {
        _damageComponent = new AddFixedDamageDecorator(damage, _damageComponent);
    }

    public void AddPercentBonusDamage(float damage)
    {
        _damageComponent = new AddPercentageDamageDecorator(damage, _damageComponent);
    }

    public void AddMinimumDamage(float minimumDamage)
    {
        _damageComponent = new ClampMinDamageDecorator(minimumDamage, _damageComponent);
    }

    public void RoundDamage(int digitsAfterPoint)
    {
        _damageComponent = new RoundDamageDecorator(digitsAfterPoint, _damageComponent);
    }

    public string GetDamageBreakdown()
    {
        return _damageComponent.CreateReport().ToMultilineString();
    }

    public void ResetDamage()
    {
        _damageComponent = new DefaultDamageComponent(_startDamage);
    }
}
