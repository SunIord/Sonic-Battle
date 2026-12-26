using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SonicBattleGame.Utils;

/// <summary>
/// Atlas de textura. É dono da textura recebida e a libera no Dispose.
/// </summary>
public class TextureAtlas : IDisposable
{
    private Texture2D _texture;
    private Dictionary<string, Rectangle> _regions;

    public TextureAtlas(Texture2D texture, string xmlPath)
    {
        _texture = texture;
        _regions = new Dictionary<string, Rectangle>();
        LoadRegions(xmlPath);
    }

    private void LoadRegions(string xmlPath)
    {
        XDocument doc = XDocument.Load(xmlPath);
        
        foreach (var sprite in doc.Descendants("sprite"))
        {
            string name = sprite.Attribute("n")?.Value;
            if (string.IsNullOrEmpty(name)) continue;
            
            int x = int.Parse(sprite.Attribute("x")?.Value ?? "0");
            int y = int.Parse(sprite.Attribute("y")?.Value ?? "0");
            int w = int.Parse(sprite.Attribute("w")?.Value ?? "0");
            int h = int.Parse(sprite.Attribute("h")?.Value ?? "0");
            
            _regions[name] = new Rectangle(x, y, w, h);
        }
    }

    public void Draw(SpriteBatch spriteBatch, string regionName, Vector2 position, Color color, 
                     SpriteEffects effects = SpriteEffects.None, float scale = 1f)
    {
        if (_regions.TryGetValue(regionName, out Rectangle source))
        {
            Rectangle dest = new Rectangle(
                (int)position.X, 
                (int)position.Y, 
                (int)(source.Width * scale), 
                (int)(source.Height * scale)
            );
            
            spriteBatch.Draw(_texture, dest, source, color, 0f, Vector2.Zero, effects, 0f);
        }
    }

    public Rectangle GetRegion(string name)
    {
        return _regions.TryGetValue(name, out Rectangle region) ? region : Rectangle.Empty;
    }
    
    public bool HasRegion(string name)
    {
        return _regions.ContainsKey(name);
    }

    public Texture2D Texture => _texture;
    
    public void Dispose()
    {
        _texture?.Dispose();
    }
}