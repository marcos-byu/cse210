using System;

// A bad habit to avoid. Each time it is recorded, the user loses points.
public class NegativeGoal : Goal
{
    private int _timesSlipped;

    public NegativeGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _timesSlipped = 0;
    }

    public NegativeGoal(string name, string description, int points, int timesSlipped)
        : base(name, description, points)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent()
    {
        _timesSlipped++;
        Console.WriteLine("Oops! Don't give up, tomorrow is a new day.");
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- Avoid! -{GetPoints()} points each time, slipped {_timesSlipped} times";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetBaseFields()}|{_timesSlipped}";
    }
}
