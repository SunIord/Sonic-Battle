using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.Graphics;

public class BackgroundRenderer
{
    private GraphicsDevice _graphicsDevice;
    private TextureAtlas _backgroundAtlas;
    private string _backgroundName;
    
    public BackgroundRenderer(GraphicsDevice graphicsDevice, string backgroundName)
    {
        _graphicsDevice = graphicsDevice;
        _backgroundName = backgroundName;
        _backgroundAtlas = TextureAtlasManager.Instance.GetAtlas(Constants.ATLAS_BACKGROUNDS);
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_backgroundAtlas == null)
        {
            System.Console.WriteLine($"⚠️ Background atlas não carregado!");
            return;
        }
        
        string bgName = _backgroundName.ToLower().Contains(".png") ? _backgroundName : $"{_backgroundName}.png";
        
        if (!_backgroundAtlas.HasRegion(bgName))
        {
            System.Console.WriteLine($"⚠️ Background '{bgName}' não encontrado no atlas!");
            return;
        }
        
        Rectangle sourceRegion = _backgroundAtlas.GetRegion(bgName);
        
        float scaleX = (float)_graphicsDevice.Viewport.Width / sourceRegion.Width;
        float scaleY = (float)_graphicsDevice.Viewport.Height / sourceRegion.Height;
        float scale = Math.Max(scaleX, scaleY);
        
        int newWidth = (int)(sourceRegion.Width * scale);
        int newHeight = (int)(sourceRegion.Height * scale);
        
        int posX = (_graphicsDevice.Viewport.Width - newWidth) / 2;
        int posY = (_graphicsDevice.Viewport.Height - newHeight) / 2;
        
        Rectangle destRect = new Rectangle(posX, posY, newWidth, newHeight);
        
        spriteBatch.Draw(_backgroundAtlas.Texture, destRect, sourceRegion, Color.White);
    }
}