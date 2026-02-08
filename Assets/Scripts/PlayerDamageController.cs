using UnityEngine;

public class PlayerDamageController : MonoBehaviour
{
    [SerializeField]
    private float _startDamage;

    private DamageComponent _damageComponent;

    private void Awake()
    {
        _damageComponent = new DefaultDamageComponent(_startDamage);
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
}
