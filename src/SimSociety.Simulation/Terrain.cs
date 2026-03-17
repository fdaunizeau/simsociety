namespace SimSociety.Simulation;

public class Terrain(int length, int width, float step) : ITerrain
{
    public int Length { get; } = length;

    public int Width { get; } = width;

    public float Step { get; } = step;
}
