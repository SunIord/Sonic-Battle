using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Graphics;
using SonicBattleGame.Utils;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Xml.Linq;
using System;

namespace SonicBattleGame.Combat;

/// <summary>
/// Gerencia as animações de um fighter específico com suporte a offsets/pivôs.
/// </summary>
public class FighterAnimations
{
    private Dictionary<string, Animation> _animations;
    private TextureAtlas _atlas;
    private string _characterName;
    
    // Classes para desserializar os offsets do JSON
    private class FrameOffset
    {
        public string frame { get; set; }
        public int x { get; set; }
        public int y { get; set; }
    }
    
    // Classes para o JSON unificado - COM OS NOMES CORRETOS (snake_case)
    private class FighterDataJson
    {
        public Dictionary<string, AnimationInfo> animations { get; set; }
        public Dictionary<string, FrameOffset> frame_offsets { get; set; }
    }
    
    private class AnimationInfo
    {
        public List<string> frame_names { get; set; }
        public float frame_duration_ms { get; set; }
        public bool loop { get; set; }
    }
    
    public FighterAnimations(string characterName, GraphicsDevice graphicsDevice)
    {
        _characterName = characterName;
        _animations = new Dictionary<string, Animation>();
        
        LoadAnimations(graphicsDevice);
    }
    
    private string FindAssetsDirectory()
    {
        string executableDir = AppDomain.CurrentDomain.BaseDirectory;
        string current = executableDir;
        
        while (current != null && !Directory.Exists(Path.Combine(current, "assets")))
        {
            string parent = Directory.GetParent(current)?.FullName;
            if (parent == current)
                break;
            current = parent;
        }
        
        if (Directory.Exists(Path.Combine(current, "assets")))
        {
            return current;
        }
        
        return Path.GetFullPath(Path.Combine(executableDir, "..", "..", "..", "..", ".."));
    }

    private void LoadAnimations(GraphicsDevice graphicsDevice)
    {
        string projectRoot = FindAssetsDirectory();
        Console.WriteLine($"Assets encontrados em: {projectRoot}");
        
        string basePath = Path.Combine(projectRoot, "assets", "fighters", _characterName.ToLower());
        
        Console.WriteLine($"Base path FINAL: {basePath}");
        Console.WriteLine($"Pasta existe: {Directory.Exists(basePath)}");
        if (Directory.Exists(basePath))
        {
            Console.WriteLine("Arquivos na pasta:");
            foreach (var file in Directory.GetFiles(basePath))
            {
                Console.WriteLine($"  - {Path.GetFileName(file)}");
            }
        }
    
        string atlasPath = Path.Combine(basePath, $"{_characterName.ToLower()}-frames.png");
        string xmlPath = Path.Combine(basePath, $"{_characterName.ToLower()}-frames.xml");
        string jsonPath = Path.Combine(basePath, $"{_characterName.ToLower()}-offsets.json");
        
        Console.WriteLine($"Procurando arquivos em:");
        Console.WriteLine($"  Atlas: {atlasPath} - Existe: {File.Exists(atlasPath)}");
        Console.WriteLine($"  XML: {xmlPath} - Existe: {File.Exists(xmlPath)}");
        Console.WriteLine($"  JSON: {jsonPath} - Existe: {File.Exists(jsonPath)}");
        
        if (File.Exists(atlasPath) && File.Exists(xmlPath))
        {
            using var stream = File.OpenRead(atlasPath);
            Texture2D texture = Texture2D.FromStream(graphicsDevice, stream);
            
            _atlas = new TextureAtlas(texture, xmlPath);
            
            FighterDataJson fighterData = null;
            
            if (File.Exists(jsonPath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(jsonPath);
                    
                    var options = new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    };
                    fighterData = JsonSerializer.Deserialize<FighterDataJson>(jsonContent, options);
                    
                    Console.WriteLine($"JSON carregado com {fighterData?.animations?.Count ?? 0} animações");
                    
                    if (fighterData?.animations != null)
                    {
                        Console.WriteLine("Animações encontradas no JSON:");
                        foreach (var animName in fighterData.animations.Keys)
                        {
                            Console.WriteLine($"  - {animName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERRO ao carregar JSON: {ex.Message}");
                    fighterData = null;
                }
            }
            
            if (fighterData?.animations != null)
            {
                LoadFromUnifiedJson(fighterData);
            }
            else
            {
                LoadAnimationsFromXml(basePath);
            }
        }
        else
        {
            Console.WriteLine($"AVISO: Arquivos não encontrados para {_characterName}");
        }
    }
    
    private void LoadFromUnifiedJson(FighterDataJson fighterData)
    {
        foreach (var animEntry in fighterData.animations)
        {
            string animName = animEntry.Key;
            AnimationInfo animInfo = animEntry.Value;
            
            List<TextureRegion> frames = new List<TextureRegion>();
            
            foreach (string frameName in animInfo.frame_names)
            {
                string[] possibleNames = GetPossibleFrameNames(frameName);
                
                string foundName = null;
                foreach (var possibleName in possibleNames)
                {
                    if (_atlas.HasRegion(possibleName))
                    {
                        foundName = possibleName;
                        break;
                    }
                }
                
                if (foundName != null)
                {
                    Rectangle rect = _atlas.GetRegion(foundName);
                    
                    Vector2 origin;
                    
                    if (fighterData.frame_offsets != null && 
                        fighterData.frame_offsets.TryGetValue(frameName, out FrameOffset offset))
                    {
                        origin = new Vector2(offset.x, offset.y);
                    }
                    else
                    {
                        origin = new Vector2(rect.Width / 2, rect.Height / 2);
                    }
                    
                    frames.Add(new TextureRegion(rect, origin, foundName));
                }
                else
                {
                    Console.WriteLine($"Frame não encontrado: {frameName}");
                    Console.WriteLine($"Tentou: {string.Join(", ", possibleNames)}");
                }
            }
            
            if (frames.Count > 0)
            {
                _animations[animName] = new Animation(animName, frames, animInfo.frame_duration_ms, animInfo.loop);
                Console.WriteLine($"Animação '{animName}' carregada com {frames.Count} frames (usando JSON)");
            }
        }
    }
    
    private void LoadAnimationsFromXml(string basePath)
    {
        Console.WriteLine("Carregando animações automaticamente do XML...");
        
        string xmlPath = Path.Combine(basePath, $"{_characterName.ToLower()}-frames.xml");
        
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML não encontrado: {xmlPath}");
            LoadIdleOnly();
            return;
        }
        
        XDocument doc = XDocument.Load(xmlPath);
        var animationGroups = new Dictionary<string, List<string>>();
        
        foreach (var sprite in doc.Descendants("sprite"))
        {
            string name = sprite.Attribute("n")?.Value;
            if (string.IsNullOrEmpty(name)) continue;
            
            string animationType = ExtractAnimationType(name);
            
            if (!string.IsNullOrEmpty(animationType))
            {
                if (!animationGroups.ContainsKey(animationType))
                {
                    animationGroups[animationType] = new List<string>();
                }
                
                if (!animationGroups[animationType].Contains(name))
                {
                    animationGroups[animationType].Add(name);
                }
            }
        }
        
        foreach (var group in animationGroups)
        {
            string animName = group.Key;
            var frameNames = group.Value;
            
            frameNames.Sort((a, b) => 
            {
                int GetFrameNumber(string name)
                {
                    string clean = name.EndsWith(".png") ? name.Substring(0, name.Length - 4) : name;
                    
                    for (int i = clean.Length - 1; i >= 0; i--)
                    {
                        if (char.IsDigit(clean[i]))
                        {
                            int start = i;
                            while (start > 0 && char.IsDigit(clean[start - 1]))
                                start--;
                            
                            if (int.TryParse(clean.Substring(start, i - start + 1), out int num))
                                return num;
                        }
                    }
                    return 0;
                }
                
                return GetFrameNumber(a).CompareTo(GetFrameNumber(b));
            });
            
            List<TextureRegion> frames = new List<TextureRegion>();
            
            foreach (var frameName in frameNames)
            {
                Rectangle rect = _atlas.GetRegion(frameName);
                Vector2 origin = new Vector2(rect.Width / 2, rect.Height / 2);
                frames.Add(new TextureRegion(rect, origin, frameName));
            }
            
            float frameDuration = 100f;
            bool loop = true;
            
            switch (animName)
            {
                case "idle":
                    frameDuration = 120f;
                    loop = true;
                    break;
                case "running":
                    frameDuration = 80f;
                    loop = true;
                    break;
                case "jumping":
                case "falling":
                case "landing":
                    frameDuration = 100f;
                    loop = false;
                    break;
            }
            
            _animations[animName] = new Animation(animName, frames, frameDuration, loop);
            Console.WriteLine($"Animação '{animName}' criada com {frames.Count} frames (auto-detectada do XML)");
        }
        
        if (_animations.Count == 0)
        {
            LoadIdleOnly();
        }
    }
    
    private string ExtractAnimationType(string frameName)
    {
        string lowerName = frameName.ToLower();
        
        if (lowerName.StartsWith("idle_")) return "idle";
        if (lowerName.StartsWith("running_")) return "running";
        if (lowerName.StartsWith("jumping-")) return "jumping";
        if (lowerName.StartsWith("falling-")) return "falling";
        if (lowerName.StartsWith("landing-")) return "landing";
        
        string cleanName = lowerName.EndsWith(".png") ? lowerName.Substring(0, lowerName.Length - 4) : lowerName;
        
        string charName = _characterName.ToLower();
        if (cleanName.Contains(charName))
        {
            int charIndex = cleanName.IndexOf(charName);
            if (charIndex > 0)
            {
                string prefix = cleanName.Substring(0, charIndex);
                
                if (prefix.EndsWith("-") || prefix.EndsWith("_"))
                    prefix = prefix.Substring(0, prefix.Length - 1);
                
                return prefix;
            }
        }
        
        return null;
    }
    
    private string[] GetPossibleFrameNames(string baseName)
    {
        return new string[] 
        { 
            baseName,
            baseName + ".png",
            baseName.Replace("-", "_"),
            baseName.Replace("-", "_") + ".png",
            baseName.Replace("_", "-"),
            baseName.Replace("_", "-") + ".png"
        };
    }
    
    private void LoadIdleOnly()
    {
        for (int i = 1; i <= 8; i++)
        {
            string[] possibleNames = new string[]
            {
                $"idle_{_characterName.ToLower()}{i}",
                $"idle_{_characterName.ToLower()}{i}.png",
                $"idle-{_characterName.ToLower()}{i}",
                $"idle-{_characterName.ToLower()}{i}.png"
            };
            
            foreach (var frameName in possibleNames)
            {
                if (_atlas.HasRegion(frameName))
                {
                    Rectangle rect = _atlas.GetRegion(frameName);
                    Vector2 origin = new Vector2(rect.Width / 2, rect.Height / 2);
                    
                    if (!_animations.ContainsKey("idle"))
                    {
                        _animations["idle"] = new Animation("idle", new List<TextureRegion>(), 100f, true);
                    }
                    
                    _animations["idle"].Frames.Add(new TextureRegion(rect, origin, frameName));
                    break;
                }
            }
        }
        
        if (_animations.ContainsKey("idle") && _animations["idle"].Frames.Count > 0)
        {
            Console.WriteLine($"Carregada animação idle com {_animations["idle"].Frames.Count} frames (fallback)");
        }
        else
        {
            Console.WriteLine($"AVISO: Nenhum frame idle encontrado para {_characterName}");
        }
    }
    
    public Animation GetAnimation(string name)
    {
        if (_animations.TryGetValue(name, out Animation animation))
            return animation;
        
        Console.WriteLine($"Animação '{name}' não encontrada. Animações disponíveis:");
        foreach (var key in _animations.Keys)
        {
            Console.WriteLine($"  - {key}");
        }
        
        return null;
    }
    
    public AnimatedSprite CreateAnimatedSprite(string animationName)
    {
        var animation = GetAnimation(animationName);
        if (animation == null)
            return null;
        
        return new AnimatedSprite(animation)
        {
            Texture = GetTexture()
        };
    }
    
    public Texture2D GetTexture()
    {
        return _atlas?.Texture;
    }
    
    public bool HasAnimations()
    {
        return _animations.Count > 0;
    }
    
    public IEnumerable<string> GetAnimationNames()
    {
        return _animations.Keys;
    }
}