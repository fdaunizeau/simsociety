namespace SimSociety;

public class SimSocietyGameOptions
{
    public const bool DefaultFullScreen = true;
    public const bool DefaultVerticalSynchronize = true;

    public int? Width { get; set; }

    public int? Height { get; set; }

    public bool FullScreen { get; set; } = DefaultFullScreen;

    public bool VerticalSynchronize { get; set; } = DefaultVerticalSynchronize;
}
