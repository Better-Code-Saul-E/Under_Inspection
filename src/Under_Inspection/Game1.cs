using System;
using Core2D.Core.Geometry;
using Core2D.Core.Input;
using Core2D.Core.Timing;
using Core2D.Graphics;
using Core2D.Scenes;
using Core2D.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Under_Inspection.Data;
using Under_Inspection.Graphics;
using Under_Inspection.Models;
using Under_Inspection.Models.Entrants;
using Under_Inspection.Models.Inspection;
using Under_Inspection.Scenes;

namespace Under_Inspection;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private GameSession _session;

    private SpriteFont _documentsFont;
    private FrameClock _clock;
    private InputTracker _input;
    private SceneManager _scenes;

    private Texture2D _pixel;

    private VirtualViewport _virtualViewport;
    private RenderTarget2D _sceneTarget;
    private bool _applyingResize;



    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);

        Content.RootDirectory = "Content";
        IsMouseVisible = true;


        var displayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;

        _graphics.PreferredBackBufferWidth = displayMode.Width / 2;
        _graphics.PreferredBackBufferHeight = displayMode.Height / 2;
    }



    protected override void Initialize()
    {
        Window.AllowUserResizing = true;

        // TODO: Add your initialization logic here
        _virtualViewport = new VirtualViewport();


        _clock = new FrameClock();
        _input = new InputTracker(_virtualViewport.ToVirtual);
        _scenes = new SceneManager();

        Window.ClientSizeChanged += OnWindowResize;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _sceneTarget = new RenderTarget2D(GraphicsDevice, _virtualViewport.VirtualWidth, _virtualViewport.VirtualHeight);

        // TODO: use this.Content to load your game content here

        _documentsFont = Content.Load<SpriteFont>("Documents");
        _documentsFont.DefaultCharacter = '-';

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        Color textColor = Color.White;
        Color panelColor = Color.DarkSlateGray;
        Color buttonColor = Color.DarkBlue;

        UIStyle style = new UIStyle(_documentsFont, _pixel, textColor, panelColor, buttonColor);


        DateOnly inspectionDate = new DateOnly(2041, 6, 1);
        EntrantGenerator generator = new EntrantGenerator(new Random());

        var entrants = generator.CreateRoster(inspectionDate, 10);
        InspectionRules rules = new InspectionRules(inspectionDate);

        FloatRect screen = new FloatRect(0, 0, _virtualViewport.VirtualWidth, _virtualViewport.VirtualHeight);

        _virtualViewport.Resize(GraphicsDevice.PresentationParameters.BackBufferWidth,
            GraphicsDevice.PresentationParameters.BackBufferHeight);

        SceneResources app = new SceneResources(style, screen, Content);
        SaveDatabase saveSlot = new SaveDatabase();

        Screens screens = new Screens(app, saveSlot);


        saveSlot.Initialize();
        Console.WriteLine($"Save slot location: {saveSlot.DatabasePath}");

        _scenes.Start(screens.Title());
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState key = Keyboard.GetState();

        if (key.IsKeyDown(Keys.P))
            Exit();


        // TODO: Add your update logic here
        var frameTime = _clock.Advance(gameTime.ElapsedGameTime);
        var inputSnapshot = _input.Capture(key, Mouse.GetState());

        _scenes.Update(new SceneFrame(frameTime, inputSnapshot));

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_sceneTarget);
        GraphicsDevice.Clear(Palette.Backdrop);

        // TODO: Add your drawing code here
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _scenes.Draw(_spriteBatch);
        _spriteBatch.End();

        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Palette.Backdrop);

        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_sceneTarget, _virtualViewport.Destination, Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void OnWindowResize(object sender, EventArgs e)
    {
        if (_applyingResize) return;
        int w = Window.ClientBounds.Width, h = Window.ClientBounds.Height;
        if (w < 1 || h < 1) return;
        if (w == _graphics.PreferredBackBufferWidth &&
            h == _graphics.PreferredBackBufferHeight) return;
        _applyingResize = true;
        _graphics.PreferredBackBufferWidth = w;
        _graphics.PreferredBackBufferHeight = h;
        _graphics.ApplyChanges();
        _virtualViewport.Resize(GraphicsDevice.PresentationParameters.BackBufferWidth,
                                GraphicsDevice.PresentationParameters.BackBufferHeight);
        _applyingResize = false;
    }

    protected override void UnloadContent()
    {
        _scenes.Shutdown();
        _sceneTarget.Dispose();
        _pixel.Dispose();
        _spriteBatch.Dispose();

        base.UnloadContent();
    }
}
