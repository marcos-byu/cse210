using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _shortName;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Records that the goal was accomplished and returns the points earned
    // (negative for bad habits).
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    // Used to save the goal to a file: "Type:field|field|field..."
    public abstract string GetStringRepresentation();

    protected string GetBaseFields()
    {
        return $"{_shortName}|{_description}|{_points}";
    }
}
