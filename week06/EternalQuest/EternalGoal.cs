public class EternalGoal : Goal
{
    private int _timesRecorded;

    public EternalGoal(string shortName, string description, int points, int timesRecorded = 0)
        : base(shortName, description, points)
    {
        _timesRecorded = timesRecorded;
    }

    public override int RecordEvent()
    {
        _timesRecorded++;
        int pointsEarned = _points;

        if (_timesRecorded % 5 == 0)
        {
            pointsEarned += 25;
        }
        return pointsEarned;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[ ] {_shortName} ({_description}) -- Recorded {_timesRecorded} times";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{_shortName},{_description},{_points},{_timesRecorded}";
    }
}