public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name ,string description, int points, bool isComplete = false)
    : base(name,description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }

        Console.WriteLine("This goal is already completed!");
        return 0;
    }
//   public override bool IsComplete() => false;
    public override bool IsComplete() => _isComplete;

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }
}