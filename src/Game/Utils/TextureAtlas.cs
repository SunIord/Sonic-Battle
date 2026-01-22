using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SonicBattle.Utils
{
    public class TextureAtlas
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
                string name = sprite.Attribute("n").Value;
                int x = int.Parse(sprite.Attribute("x").Value);
                int y = int.Parse(sprite.Attribute("y").Value);
                int w = int.Parse(sprite.Attribute("w").Value);
                int h = int.Parse(sprite.Attribute("h").Value);
                
                _regions[name] = new Rectangle(x, y, w, h);
            }
        }

        public void Draw(SpriteBatch spriteBatch, string regionName, Vector2 position, Color color)
        {
            if (_regions.TryGetValue(regionName, out Rectangle source))
            {
                spriteBatch.Draw(_texture, position, source, color);
            }
        }

        public Rectangle GetRegion(string name)
        {
            return _regions.TryGetValue(name, out Rectangle region) ? region : Rectangle.Empty;
        }

        public Texture2D Texture => _texture;
    }
}