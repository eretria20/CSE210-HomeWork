using System;
public abstract class Goal
{
    private string _ShortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _ShortName = name;
        _description = description;
        _points = points;
    }
//   public override int RecordEvent()
    public string GetName() => _ShortName;
    public string GetDescription()=> _description;
    public int GetPoints() => _points;

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string
    GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string statusBox = IsComplete() ? "[X]": "[]";
        return $"{statusBox} {_ShortName} ({_description})"; 
    }
}
