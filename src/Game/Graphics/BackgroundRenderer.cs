using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace SonicBattleGame.Graphics;

public class BackgroundRenderer
{
    private Texture2D _texture;
    private GraphicsDevice _graphicsDevice;
    
    public BackgroundRenderer(GraphicsDevice graphicsDevice, Texture2D texture)
    {
        _graphicsDevice = graphicsDevice;
        _texture = texture;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        float scaleX = (float)_graphicsDevice.Viewport.Width / _texture.Width;
        float scaleY = (float)_graphicsDevice.Viewport.Height / _texture.Height;
        float scale = Math.Max(scaleX, scaleY);
        
        int newWidth = (int)(_texture.Width * scale);
        int newHeight = (int)(_texture.Height * scale);
        
        int posX = (_graphicsDevice.Viewport.Width - newWidth) / 2;
        int posY = (_graphicsDevice.Viewport.Height - newHeight) / 2;
        
        spriteBatch.Draw(_texture, 
            new Rectangle(posX, posY, newWidth, newHeight), 
            Color.White);
    }
}