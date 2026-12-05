public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
    : base(name, description, points)
    {
    }
//   public override int RecordEvent()
    public override int RecordEvent()
    {
        return -Math.Abs(GetPoints());
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- penalty: -{Math.Abs(GetPoints())} points";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetName()}|{GetDescription()}|{GetPoints}";
    }
    
    
} 