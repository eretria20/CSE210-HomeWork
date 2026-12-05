class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50 / 1000.0 * 0.62;
    }

    public override double GetSpeed()
    {
        if(GetMinutes() == 0) return 0;
        return (GetDistance() / GetMinutes()) * 60;
    }

    public override double GetPace()
    {
       double distance = GetDistance();
        if (GetDistance() == 0) return 0;
        return GetMinutes() / GetDistance();
    }
}