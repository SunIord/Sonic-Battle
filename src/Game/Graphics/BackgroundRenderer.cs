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
        _backgroundName = backgroundName.ToLower().Contains(".png") ? backgroundName : $"{backgroundName}.png";
        _backgroundAtlas = TextureAtlasManager.Instance.GetAtlas(Constants.ATLAS_BACKGROUNDS);
        
        // Avisa aqui, uma vez: no Draw a mensagem se repetiria a cada frame
        if (_backgroundAtlas == null)
            Logger.Warning($"Background '{_backgroundName}' não será desenhado: atlas não carregado");
        else if (!_backgroundAtlas.HasRegion(_backgroundName))
            Logger.Warning($"Background '{_backgroundName}' não encontrado no atlas");
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_backgroundAtlas == null || !_backgroundAtlas.HasRegion(_backgroundName))
            return;
        
        Rectangle sourceRegion = _backgroundAtlas.GetRegion(_backgroundName);
        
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