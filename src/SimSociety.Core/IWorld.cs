namespace SimSociety;

public interface IWorld
{
    float Length { get; }

    float Width { get; }

    ITerrain Terrain { get; }

    WorldTime WorldTime { get; }
}
