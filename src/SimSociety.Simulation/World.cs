namespace SimSociety.Simulation;

public class World(int length, int width, float step) : IWorld
{
    public ITerrain Terrain { get; set; } = new Terrain(length, width, step);

    public float Length { get; } = length * step;

    public float Width { get; } = width * step;

    public WorldTime WorldTime { get; set; }

    public void Update(TimeSpan elapsedTime)
    {
        WorldTime = new WorldTime(WorldTime.TotalWorldTime + elapsedTime);
    }
}
