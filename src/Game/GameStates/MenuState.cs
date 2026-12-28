using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.Graphics;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.GameStates;

public class MenuState : IGameState, IDisposable
{
    private BackgroundRenderer _backgroundRenderer;
    private SpriteFont _menuFont;
    private GraphicsDevice _graphicsDevice;
    private GameStateManager _stateManager;
    
    private float _blinkTimer = 0f;
    private bool _showPressStart = true;
    private bool _spaceWasPressed = Keyboard.GetState().IsKeyDown(Keys.Space); // Quem vem da pausa pode ainda segurá-la
    private bool _disposed = false;
    
    public MenuState(GraphicsDevice graphicsDevice, SpriteFont menuFont, GameStateManager stateManager)
    {
        _graphicsDevice = graphicsDevice;
        _backgroundRenderer = new BackgroundRenderer(graphicsDevice, Constants.BG_MENU);
        _menuFont = menuFont;
        _stateManager = stateManager;
    }
    
    public void Update(GameTime gameTime)
    {
        if (_disposed)
            return;
        
        _blinkTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_blinkTimer > Constants.BLINK_INTERVAL)
        {
            _blinkTimer = 0;
            _showPressStart = !_showPressStart;
        }
        
        bool spaceIsPressed = Keyboard.GetState().IsKeyDown(Keys.Space);
        
        if (spaceIsPressed && !_spaceWasPressed)
        {
            _spaceWasPressed = true;
            _stateManager.ChangeState(new CharacterSelectState(_graphicsDevice, _stateManager));
            return;
        }
        
        _spaceWasPressed = spaceIsPressed;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_disposed)
            return;
        
        _backgroundRenderer.Draw(spriteBatch);
        
        if (_showPressStart)
        {
            Vector2 textSize = _menuFont.MeasureString(Constants.PRESS_START_TEXT) * 1.5f;
            Vector2 position = new Vector2(
                _graphicsDevice.Viewport.Width / 2 - textSize.X / 2,
                600
            );
            
            spriteBatch.DrawString(
                _menuFont,
                Constants.PRESS_START_TEXT,
                position,
                Color.GhostWhite,
                0f,
                Vector2.Zero,
                1.5f,
                SpriteEffects.None,
                0f
            );
        }
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;
        
        if (disposing)
        {
            // MenuState não possui recursos para liberar
            // Mantido para consistência
        }
        
        _disposed = true;
    }
    
    ~MenuState()
    {
        Dispose(false);
    }
}