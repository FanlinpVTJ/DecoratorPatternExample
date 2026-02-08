using System.Collections.Generic;
using System.Text;

public sealed class DamageCalculationReport
{
    private readonly List<DamageCalculationStep> _steps = new List<DamageCalculationStep>();

    public IReadOnlyList<DamageCalculationStep> Steps => _steps;

    public float CurrentDamage => _steps.Count == 0 ? 0f : _steps[_steps.Count - 1].After;

    public void AddStep(string stepName, float before, float after, string details)
    {
        _steps.Add(new DamageCalculationStep(stepName, before, after, details));
    }

    public string ToMultilineString()
    {
        if (_steps.Count == 0)
        {
            return "No steps recorded.";
        }

        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < _steps.Count; i++)
        {
            DamageCalculationStep step = _steps[i];
            builder.Append(i + 1)
                .Append(". ")
                .Append(step.StepName)
                .Append(": ")
                .Append(step.Before.ToString("0.##"))
                .Append(" -> ")
                .Append(step.After.ToString("0.##"))
                .Append(" (")
                .Append(step.Details)
                .Append(')');

            if (i < _steps.Count - 1)
            {
                builder.AppendLine();
            }
        }

        return builder.ToString();
    }
}

public readonly struct DamageCalculationStep
{
    public readonly string StepName;
    public readonly float Before;
    public readonly float After;
    public readonly string Details;

    public DamageCalculationStep(string stepName, float before, float after, string details)
    {
        StepName = stepName;
        Before = before;
        After = after;
        Details = details;
    }
}
