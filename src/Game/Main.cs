using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.GameStates;
using SonicBattleGame.Utils;
using System.IO;

namespace SonicBattleGame;

public class Main : Game
{
    public static Main Instance { get; private set; }
    
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    private GameStateManager _stateManager;

    public Main()
    {
        Instance = this;
        
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        
        _graphics.PreferredBackBufferWidth = Constants.WINDOW_WIDTH;
        _graphics.PreferredBackBufferHeight = Constants.WINDOW_HEIGHT;
        _graphics.ApplyChanges();
        
        Window.Title = Constants.GAME_TITLE;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        _stateManager = new GameStateManager();
        
        Texture2D menuBackground = Texture2D.FromStream(GraphicsDevice, 
            File.OpenRead(Constants.MENU_BACKGROUND_PATH));
        
        SpriteFont menuFont = Content.Load<SpriteFont>(Constants.MENU_FONT_NAME);
        
        MenuState menuState = new MenuState(GraphicsDevice, menuBackground, menuFont, _stateManager);
        _stateManager.ChangeState(menuState);
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        
        _stateManager.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        
        _spriteBatch.Begin();
        _stateManager.Draw(_spriteBatch);
        _spriteBatch.End();
        
        base.Draw(gameTime);
    }
}