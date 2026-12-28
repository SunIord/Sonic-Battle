using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.GameStates;
using SonicBattleGame.Utils;

namespace SonicBattleGame;

public class Main : Game
{
    public static Main Instance { get; private set; }
    
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    private GameStateManager _stateManager;
    private bool _exitWasPressed;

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
        
        // Carrega os texture atlases
        TextureAtlasManager.Instance.LoadAtlases(GraphicsDevice);
        
        _stateManager = new GameStateManager();
        
        SpriteFont menuFont = Content.Load<SpriteFont>(Constants.MENU_FONT_NAME);
        
        MenuState menuState = new MenuState(GraphicsDevice, menuFont, _stateManager);
        _stateManager.ChangeState(menuState);
    }

    protected override void Update(GameTime gameTime)
    {
        // Na luta, Esc é a pausa. Só no press: o Esc que ainda vem segurado de lá não fecha o jogo
        bool exitPressed = Keyboard.GetState().IsKeyDown(Keys.Escape);
        if (exitPressed && !_exitWasPressed && _stateManager.CurrentState is not FightState)
            Exit();
        _exitWasPressed = exitPressed;
        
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
    
    protected override void UnloadContent()
    {
        // Estado primeiro: ele ainda pode referenciar os atlases compartilhados
        _stateManager?.ChangeState(null);
        TextureAtlasManager.Instance.Unload();
        _spriteBatch?.Dispose();
        base.UnloadContent();
    }
}