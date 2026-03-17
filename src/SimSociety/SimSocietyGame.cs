using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SimSociety.Simulation;

namespace SimSociety;

public class SimSocietyGame : Game
{
    private readonly ILogger<SimSocietyGame> _logger;

    private readonly SimSocietyGameOptions _options;

    private readonly GraphicsDeviceManager _graphicsDeviceManager;

    private RasterizerState _rasterizerState = null!;

    private World _world = null!;

    public SimSocietyGame(ILogger<SimSocietyGame> logger, IOptions<SimSocietyGameOptions> optionsAccessor)
    {
        _logger = logger;
        _options = optionsAccessor.Value;

        DisplayMode displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;

        int backBufferWidth = _options.Width ?? displayMode.Width;
        int backBufferHeight = _options.Height ?? displayMode.Height;

        _graphicsDeviceManager = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = backBufferWidth,
            PreferredBackBufferHeight = backBufferHeight,
            IsFullScreen = _options.FullScreen,
            SynchronizeWithVerticalRetrace = _options.VerticalSynchronize
        };

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _world = new World(64, 64, 1.0f);
    }

    protected override void Initialize()
    {
        _logger.LogInformation("Initialize()");

        _graphicsDeviceManager.ApplyChanges();

        _rasterizerState = new RasterizerState
        {
            CullMode = CullMode.None
        };

        base.Initialize();
    }

    protected override void Update(GameTime gameTime)
    {
        _logger.LogTrace("Update frame");

        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        _world.Update(gameTime.ElapsedGameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.RasterizerState = _rasterizerState;

        GraphicsDevice.Clear(Color.CornflowerBlue);

        base.Draw(gameTime);
    }
}
