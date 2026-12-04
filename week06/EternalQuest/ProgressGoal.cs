using System;

public class ProgressGoal : Goal
{
    private int _currentAmount;
    private int _targetAmount;
    private int _bonus;

    public ProgressGoal(string shortName, string description, int points, int targetAmount, int bonus, int currentAmount = 0)
        : base(shortName, description, points)
    {
        _targetAmount = targetAmount;
        _bonus = bonus;
        _currentAmount = currentAmount;
    }

    public override int RecordEvent()
    {
        Console.Write("How much progress did you make? ");
        int amount = int.Parse(Console.ReadLine());
        _currentAmount += amount;

        int pointsEarned = _points * amount;

        if (IsComplete())
        {
            pointsEarned += _bonus;
        }
        return pointsEarned;
    }

    public override bool IsComplete()
    {
        return _currentAmount >= _targetAmount;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description}) -- Progress: {_currentAmount}/{_targetAmount}";
    }

    public override string GetStringRepresentation()
    {
        return $"ProgressGoal:{_shortName},{_description},{_points},{_targetAmount},{_bonus},{_currentAmount}";
    }
}