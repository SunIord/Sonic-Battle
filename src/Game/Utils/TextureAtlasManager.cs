using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Utils;
using System.Collections.Generic;
using System.IO;

namespace SonicBattleGame.Utils;

public class TextureAtlasManager
{
    private static TextureAtlasManager _instance;
    public static TextureAtlasManager Instance => _instance ??= new TextureAtlasManager();

    private Dictionary<string, TextureAtlas> _atlases;

    private TextureAtlasManager()
    {
        _atlases = new Dictionary<string, TextureAtlas>();
    }

    public void LoadAtlases(GraphicsDevice graphics)
    {
        LoadAtlas(Constants.ATLAS_ICONS, graphics);
        LoadAtlas(Constants.ATLAS_PREVIEWS, graphics);
        LoadAtlas(Constants.ATLAS_BACKGROUNDS, graphics);
    }
    
    public void LoadAtlas(string atlasName, GraphicsDevice graphics)
    {
        try
        {
            string texturePath = Path.Combine(Constants.ATLASES_PATH, $"{atlasName}-atlas.png");
            string xmlPath = Path.Combine(Constants.ATLASES_PATH, $"{atlasName}-atlas.xml");
            
            if (!File.Exists(texturePath))
            {
                System.Console.WriteLine($"⚠️ Atlas '{atlasName}' não encontrado: {texturePath}");
                return;
            }
            
            if (!File.Exists(xmlPath))
            {
                System.Console.WriteLine($"⚠️ XML do atlas '{atlasName}' não encontrado: {xmlPath}");
                return;
            }
            
            using var stream = File.OpenRead(texturePath);
            // SpriteBatch usa AlphaBlend (alpha pré-multiplicado) por padrão
            Texture2D texture = Texture2D.FromStream(graphics, stream, DefaultColorProcessors.PremultiplyAlpha);
            
            _atlases[atlasName] = new TextureAtlas(texture, xmlPath);
            
            System.Console.WriteLine($"✅ Atlas '{atlasName}' carregado com sucesso!");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"❌ Erro ao carregar atlas '{atlasName}': {ex.Message}");
        }
    }

    public TextureAtlas GetAtlas(string name)
    {
        return _atlases.TryGetValue(name, out TextureAtlas atlas) ? atlas : null;
    }

    public void Unload()
    {
        foreach (var atlas in _atlases.Values)
        {
            atlas.Dispose();
        }
        _atlases.Clear();
    }
}