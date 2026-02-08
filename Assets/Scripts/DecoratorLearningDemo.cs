using UnityEngine;

public class DecoratorLearningDemo : MonoBehaviour
{
    [Header("Input Values")]
    [SerializeField] private float _baseDamage = 25f;
    [SerializeField] private float _fixedBonus = 15f;
    [SerializeField] private float _percentBonus = 0.5f;
    [SerializeField] private float _minimumDamage = 40f;
    [SerializeField] private int _roundDigits = 0;

    [ContextMenu("Run Decorator Comparison")]
    public void RunDecoratorComparison()
    {
        DamageComponent chainA = new DefaultDamageComponent(_baseDamage);
        chainA = new AddFixedDamageDecorator(_fixedBonus, chainA);
        chainA = new AddPercentageDamageDecorator(_percentBonus, chainA);
        chainA = new RoundDamageDecorator(_roundDigits, chainA);

        DamageComponent chainB = new DefaultDamageComponent(_baseDamage);
        chainB = new AddPercentageDamageDecorator(_percentBonus, chainB);
        chainB = new AddFixedDamageDecorator(_fixedBonus, chainB);
        chainB = new RoundDamageDecorator(_roundDigits, chainB);

        DamageComponent chainC = new DefaultDamageComponent(_baseDamage);
        chainC = new AddPercentageDamageDecorator(_percentBonus, chainC);
        chainC = new AddFixedDamageDecorator(_fixedBonus, chainC);
        chainC = new ClampMinDamageDecorator(_minimumDamage, chainC);
        chainC = new RoundDamageDecorator(_roundDigits, chainC);

        LogChain("A: +Fixed -> +Percent -> Round", chainA);
        LogChain("B: +Percent -> +Fixed -> Round", chainB);
        LogChain("C: +Percent -> +Fixed -> MinClamp -> Round", chainC);

        float difference = chainA.GetDamage() - chainB.GetDamage();
        Debug.Log("Difference A-B: " + difference.ToString("0.##"));
    }

    private static void LogChain(string title, DamageComponent chain)
    {
        DamageCalculationReport report = chain.CreateReport();
        Debug.Log(title + " = " + chain.GetDamage().ToString("0.##") + "\n" + report.ToMultilineString());
    }
}
