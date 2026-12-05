public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
    : base(name,description,points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }
//   public override int RecordEvent()
    public override int RecordEvent()
    {
        if (_amountCompleted < _target)
        {
            _amountCompleted++;
            if (_amountCompleted == _target)
            {
                Console.WriteLine($"***BONUS UNLOCKED! You earned an extra {_bonus} points!***");
                return GetPoints() + _bonus;
            }
            return GetPoints();
        }

        Console.WriteLine("This checklist goal is already completely finished!");
        return 0;
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override string GetDetailsString()
    {
        string statusBox = IsComplete() ? "[X]": "[]";

        return $"{statusBox} {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_bonus}|{_target}|{_amountCompleted}";
    }
        
}