namespace SimSociety;

public readonly struct WorldTime(TimeSpan totalTime)
{
    public TimeSpan TotalWorldTime { get; } = totalTime;
}
