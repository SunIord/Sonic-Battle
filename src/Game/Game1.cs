using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using System;
using System.IO;

namespace SonicBattleGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    private Texture2D _menuBackground;
    private SpriteFont _menuFont;
    
    private float _blinkTimer = 0f;
    private bool _showPressStart = true;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();
        
        Window.Title = "Sonic Battle 1.0.0";
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        // Carrega background
        _menuBackground = Texture2D.FromStream(GraphicsDevice, 
            File.OpenRead("../../assets/menu/background.png"));
        
        // Carrega fonte
        _menuFont = Content.Load<SpriteFont>("MenuFont");
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        
        _blinkTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_blinkTimer > 0.5f)
        {
            _blinkTimer = 0;
            _showPressStart = !_showPressStart;
        }
        
        if (Keyboard.GetState().IsKeyDown(Keys.Space))
        {
            Console.WriteLine("🎮 SPACE pressionado!");
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();
        
        // Background
        float scaleX = (float)GraphicsDevice.Viewport.Width / _menuBackground.Width;
        float scaleY = (float)GraphicsDevice.Viewport.Height / _menuBackground.Height;
        float scale = Math.Max(scaleX, scaleY);
        
        int newWidth = (int)(_menuBackground.Width * scale);
        int newHeight = (int)(_menuBackground.Height * scale);
        
        int posX = (GraphicsDevice.Viewport.Width - newWidth) / 2;
        int posY = (GraphicsDevice.Viewport.Height - newHeight) / 2;
        
        _spriteBatch.Draw(_menuBackground, 
            new Rectangle(posX, posY, newWidth, newHeight), 
            Color.White);
        
        // Texto piscante
        if (_showPressStart)
        {
            Vector2 textSize = _menuFont.MeasureString("PRESS SPACE TO START") * 1.5f;
            Vector2 position = new Vector2(
                GraphicsDevice.Viewport.Width / 2 - textSize.X / 2,
                600
            );
            
            _spriteBatch.DrawString(
                _menuFont,
                "PRESS SPACE TO START",
                position,
                Color.GhostWhite,
                0f,
                Vector2.Zero,
                1.5f,
                SpriteEffects.None,
                0f
            );
        }
        
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}