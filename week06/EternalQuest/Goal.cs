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

    public string GetShortName()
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

    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string statusBox = IsComplete() ? "[X]" : "[ ]";
        return $"{statusBox} {_shortName} ({_description})";
    }

    public abstract string GetStringRepresentation();

    public static Goal FromStringRepresentation(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        string[] topParts = line.Split(":", 2);
        if (topParts.Length != 2)
        {
            return null;
        }

        string goalType = topParts[0].Trim();
        string[] fields = topParts[1].Split(",");

        if (goalType == "SimpleGoal" && fields.Length >= 4)
        {
            string name = fields[0];
            string description = fields[1];
            int points = int.Parse(fields[2]);
            bool isComplete = bool.Parse(fields[3]);
            return new SimpleGoal(name, description, points, isComplete);
        }
        else if (goalType == "EternalGoal" && fields.Length >= 3)
        {
            string name = fields[0];
            string description = fields[1];
            int points = int.Parse(fields[2]);
            return new EternalGoal(name, description, points);
        }
        else if (goalType == "ChecklistGoal" && fields.Length >= 6)
        {
            string name = fields[0];
            string description = fields[1];
            int points = int.Parse(fields[2]);
            int bonus = int.Parse(fields[3]);
            int target = int.Parse(fields[4]);
            int amountCompleted = int.Parse(fields[5]);
            return new ChecklistGoal(name, description, points, target, bonus, amountCompleted);
        }

        return null;
    }
}