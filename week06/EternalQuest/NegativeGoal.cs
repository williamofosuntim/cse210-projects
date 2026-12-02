public class NegativeGoal : Goal
{
    private int _timesDone;

    public NegativeGoal(string shortName, string description, int points, int timesDone = 0)
        : base(shortName, description, points)
    {
        _timesDone = timesDone;
    }

    public override int RecordEvent()
    {
        _timesDone++;
        return -_points;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[ ] {_shortName} ({_description}) -- Slipped {_timesDone} times, -{_points} pts each";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName},{_description},{_points},{_timesDone}";
    }
}