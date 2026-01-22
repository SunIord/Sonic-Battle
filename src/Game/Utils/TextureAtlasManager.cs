using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace SonicBattle.Utils
{
    public class TextureAtlasManager
    {
        private static TextureAtlasManager _instance;
        public static TextureAtlasManager Instance => _instance ??= new TextureAtlasManager();

        private Dictionary<string, TextureAtlas> _atlases;

        private TextureAtlasManager()
        {
            _atlases = new Dictionary<string, TextureAtlas>();
        }

        public void LoadAtlases(ContentManager content, GraphicsDevice graphics)
        {
            // Carrega os atlases
            LoadAtlas("icons", content, graphics);
            LoadAtlas("previews", content, graphics);
            LoadAtlas("backgrounds", content, graphics);
        }

       private void LoadAtlas(string name, ContentManager content, GraphicsDevice graphics)
        {
            // Carregar a textura pelo Content Pipeline
            string texturePath = $"atlases/{name}-atlas";
            Texture2D texture = content.Load<Texture2D>(texturePath);
            
            // ⚠️ Ajuste o caminho do XML conforme sua estrutura de pastas
            // Se o XML está em Content/atlases/, use:
            string xmlPath = $"Content/atlases/{name}-atlas.xml";
            
            // OU se está em assets/atlases/, use:
            // string xmlPath = $"assets/atlases/{name}-atlas.xml";
            
            _atlases[name] = new TextureAtlas(texture, xmlPath);
        }

        public TextureAtlas GetAtlas(string name)
        {
            return _atlases.TryGetValue(name, out TextureAtlas atlas) ? atlas : null;
        }

        public void Unload()
        {
            _atlases.Clear();
        }
    }
}