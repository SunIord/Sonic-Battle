using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using SonicBattleGame.Input;
using System.Collections.Generic;
using System.IO;


namespace SonicBattleGame.GameStates;

public class CharacterSelectState : IGameState
{
    private GraphicsDevice _graphicsDevice;
    private GameStateManager _stateManager;
    private Texture2D _pixel;
    private Texture2D _backgroundTexture;
    private SpriteFont _font;
    
    private CharacterGrid _characterGrid;
    private PlayerSelector _player1Selector;
    private PlayerSelector _player2Selector;
    private CharacterPreview _player1Preview;
    private CharacterPreview _player2Preview;
    private MouseController _mouseController;
    
    private List<CharacterData> _characters;
    private float _inputDelayTimer = 0f;
    private const float INPUT_DELAY = 0.2f;
    
    public CharacterSelectState(GraphicsDevice graphicsDevice, GameStateManager stateManager)
    {
        _graphicsDevice = graphicsDevice;
        _stateManager = stateManager;
        
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        
        _backgroundTexture = Texture2D.FromStream(graphicsDevice, 
            File.OpenRead(Constants.SELECT_BACKGROUND_PATH));
        
        _characters = CharacterDatabase.GetAllCharacters();
        
        int screenWidth = graphicsDevice.Viewport.Width;
        int screenHeight = graphicsDevice.Viewport.Height;
        
        int sideWidth = screenWidth / 4;
        int centerWidth = screenWidth / 2;
        
        Rectangle leftArea = new Rectangle(0, 0, sideWidth, screenHeight);
        Rectangle centerArea = new Rectangle(sideWidth, 0, centerWidth, screenHeight);
        Rectangle rightArea = new Rectangle(sideWidth + centerWidth, 0, sideWidth, screenHeight);
        
        _characterGrid = new CharacterGrid(_characters, centerArea, graphicsDevice);
        
        _player1Selector = new PlayerSelector(_characters.Count, _characterGrid, Keys.W, Keys.S, Keys.A, Keys.D, Keys.Space, Keys.Back);
        _player2Selector = new PlayerSelector(_characters.Count, _characterGrid, Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.Enter, Keys.NumPad0);
        
        // Carrega a fonte do Content
        try
        {
            _font = Main.Instance.Content != null ? 
                Main.Instance.Content.Load<SpriteFont>("MenuFont") : null;
        }
        catch
        {
            _font = null;
        }
        
        _player1Preview = new CharacterPreview(leftArea, graphicsDevice, false, _font);
        _player2Preview = new CharacterPreview(rightArea, graphicsDevice, true, _font);
        
        _mouseController = new MouseController(_characterGrid, _player1Selector, _player2Selector);
    }
    
    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        _inputDelayTimer += deltaTime;
        
        if (_inputDelayTimer >= INPUT_DELAY)
        {
            _player1Selector.Update();
            _player2Selector.Update();
        }
        
        _mouseController.Update(_characterGrid.GridPositions);
        
        CharacterData p1Character = _characterGrid.GetCharacter(_player1Selector.CurrentIndex);
        CharacterData p2Character = _characterGrid.GetCharacter(_player2Selector.CurrentIndex);
        
        bool sameCharacter = p1Character != null && p2Character != null && 
                            p1Character.Name == p2Character.Name && 
                            p1Character.IsUnlocked;
        
        _player1Preview.Update(p1Character, false);
        _player2Preview.Update(p2Character, sameCharacter);
        
        if (_player1Selector.IsConfirmed && _player2Selector.IsConfirmed)
        {
            _stateManager.ChangeState(new FightState(_graphicsDevice));
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_backgroundTexture, Vector2.Zero, Color.White);
        
        _characterGrid.Draw(spriteBatch, _pixel, 
            _player1Selector.CurrentIndex, _player2Selector.CurrentIndex, 
            _player1Selector.IsConfirmed, _player2Selector.IsConfirmed);
        
        _player1Preview.Draw(spriteBatch);
        _player2Preview.Draw(spriteBatch);
    }
}