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
/// É dono do atlas do fighter e o libera no Dispose.
/// </summary>
public class FighterAnimations : IDisposable
{
    private Dictionary<string, Animation> _animations;
    private TextureAtlas _atlas;
    private string _characterName;
    private readonly HashSet<string> _reportedMissing = new HashSet<string>();
    
    // Classes para desserializar os offsets do JSON
    private class FrameOffset
    {
        public string frame { get; set; }
        public int x { get; set; }
        public int y { get; set; }
    }
    
    private class CircleJson
    {
        public float x { get; set; }
        public float y { get; set; }
        public float radius { get; set; }
    }
    
    // Classes para o JSON unificado - COM OS NOMES CORRETOS (snake_case)
    private class FighterDataJson
    {
        public Dictionary<string, AnimationInfo> animations { get; set; }
        public Dictionary<string, FrameOffset> frame_offsets { get; set; }
        public Dictionary<string, List<CircleJson>> hurtboxes { get; set; } // Opcional: por frame
    }
    
    private class AnimationInfo
    {
        public List<string> frame_names { get; set; }
        public float frame_duration_ms { get; set; }
        public List<float> frame_durations_ms { get; set; } // Opcional: um valor por frame
        public bool loop { get; set; }
        public Dictionary<string, List<CircleJson>> hitboxes { get; set; } // Opcional: só os frames que acertam
    }
    
    public FighterAnimations(string characterName, GraphicsDevice graphicsDevice)
    {
        _characterName = characterName;
        _animations = new Dictionary<string, Animation>();
        
        LoadAnimations(graphicsDevice);
    }
    
    private void LoadAnimations(GraphicsDevice graphicsDevice)
    {
        string basePath = Path.Combine(Constants.FIGHTERS_PATH, _characterName.ToLower());
        
        string atlasPath = Path.Combine(basePath, $"{_characterName.ToLower()}-frames.png");
        string xmlPath = Path.Combine(basePath, $"{_characterName.ToLower()}-frames.xml");
        string jsonPath = Path.Combine(basePath, $"{_characterName.ToLower()}-offsets.json");
        
        if (File.Exists(atlasPath) && File.Exists(xmlPath))
        {
            _atlas = LoadAtlas(graphicsDevice, atlasPath, xmlPath);
            if (_atlas == null) return;
            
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
                }
                catch (Exception ex)
                {
                    Logger.Error($"Falha ao carregar {jsonPath}: {ex.Message}");
                    fighterData = null;
                }
            }
            
            if (fighterData?.animations != null)
            {
                LoadFromUnifiedJson(fighterData);
            }
            
            // Sem JSON, JSON inválido ou sem nenhuma animação utilizável
            if (_animations.Count == 0)
            {
                Logger.Warning($"{_characterName}: JSON ausente ou sem animações utilizáveis ({jsonPath}); " +
                               "usando só o XML, sem pivôs nem hitboxes");
                LoadAnimationsFromXml(basePath);
            }
            
            if (Logger.GameEnabled)
                Logger.Game($"{_characterName}: {_animations.Count} animações carregadas");
        }
        else
        {
            Logger.Warning($"{_characterName}: sem sprites, PNG ou XML não encontrado em {basePath}");
        }
    }
    
    /// <summary>
    /// PNG ou XML inválido não impede a luta: retorna null e o fighter usa o retângulo de fallback.
    /// </summary>
    private TextureAtlas LoadAtlas(GraphicsDevice graphicsDevice, string atlasPath, string xmlPath)
    {
        Texture2D texture = null;
        
        try
        {
            using var stream = File.OpenRead(atlasPath);
            texture = Texture2D.FromStream(graphicsDevice, stream, DefaultColorProcessors.PremultiplyAlpha);
            return new TextureAtlas(texture, xmlPath);
        }
        catch (Exception ex)
        {
            texture?.Dispose();
            Logger.Error($"{_characterName}: falha ao carregar os sprites ({atlasPath}): {ex.Message}");
            return null;
        }
    }
    
    private void LoadFromUnifiedJson(FighterDataJson fighterData)
    {
        foreach (var animEntry in fighterData.animations)
        {
            string animName = animEntry.Key;
            AnimationInfo animInfo = animEntry.Value;
            
            bool hasFrameDurations = animInfo?.frame_names != null && animInfo.frame_durations_ms != null &&
                                     animInfo.frame_durations_ms.Count == animInfo.frame_names.Count &&
                                     animInfo.frame_durations_ms.TrueForAll(ms => ms > 0);
            
            if (animInfo?.frame_names == null || (!hasFrameDurations && animInfo.frame_duration_ms <= 0))
            {
                Logger.Warning($"Animação '{animName}' ignorada: frame_names ausente ou durações inválidas");
                continue;
            }
            
            if (animInfo.hitboxes != null)
            {
                foreach (string frameName in animInfo.hitboxes.Keys)
                {
                    if (!animInfo.frame_names.Contains(frameName))
                        Logger.Warning($"Hitboxes de '{animName}' citam um frame que não está na animação: {frameName}");
                }
            }
            
            List<TextureRegion> frames = new List<TextureRegion>();
            List<TimeSpan> frameDurations = new List<TimeSpan>();
            
            for (int i = 0; i < animInfo.frame_names.Count; i++)
            {
                string frameName = animInfo.frame_names[i];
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
                        Logger.Warning($"Frame de '{animName}' sem pivô em frame_offsets, usando o centro: {frameName}");
                    }
                    
                    frames.Add(new TextureRegion(rect, origin, foundName)
                    {
                        Hurtboxes = GetCircles(fighterData.hurtboxes, frameName),
                        Hitboxes = GetCircles(animInfo.hitboxes, frameName)
                    });
                    
                    if (hasFrameDurations)
                        frameDurations.Add(TimeSpan.FromMilliseconds(animInfo.frame_durations_ms[i]));
                }
                else
                {
                    Logger.Warning($"Frame de '{animName}' não encontrado no atlas: {frameName} " +
                                   $"(tentou: {string.Join(", ", possibleNames)})");
                }
            }
            
            if (frames.Count > 0)
            {
                _animations[animName] = new Animation(animName, frames, animInfo.frame_duration_ms, animInfo.loop);
                
                if (hasFrameDurations)
                    _animations[animName].FrameDurations = frameDurations;
            }
        }
    }
    
    private static List<Circle> GetCircles(Dictionary<string, List<CircleJson>> circlesByFrame, string frameName)
    {
        if (circlesByFrame == null || !circlesByFrame.TryGetValue(frameName, out List<CircleJson> entries) || entries == null)
            return null;
        
        var circles = new List<Circle>();
        
        foreach (CircleJson entry in entries)
        {
            if (entry != null && entry.radius > 0)
                circles.Add(new Circle(new Vector2(entry.x, entry.y), entry.radius));
            else
                Logger.Warning($"Círculo de colisão ignorado em '{frameName}': raio inválido");
        }
        
        return circles.Count > 0 ? circles : null;
    }
    
    private void LoadAnimationsFromXml(string basePath)
    {
        string xmlPath = Path.Combine(basePath, $"{_characterName.ToLower()}-frames.xml");
        
        if (!File.Exists(xmlPath))
        {
            Logger.Warning($"XML não encontrado: {xmlPath}");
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
                case "run":
                    frameDuration = 80f;
                    loop = true;
                    break;
                case "jump":
                case "fall":
                case "land":
                    frameDuration = 100f;
                    loop = false;
                    break;
                case "hurt":
                case "ko_fall":
                case "defeated":
                case "victory":
                    frameDuration = 100f;
                    loop = false;
                    break;
                default:
                    // Golpes de qualquer personagem usam o prefixo "attack_"
                    if (animName.StartsWith("attack_"))
                    {
                        frameDuration = 80f;
                        loop = false;
                    }
                    break;
            }
            
            _animations[animName] = new Animation(animName, frames, frameDuration, loop);
        }
        
        if (_animations.Count == 0)
        {
            LoadIdleOnly();
        }
    }
    
    private string ExtractAnimationType(string frameName)
    {
        string lowerName = frameName.ToLower();
        
        // Converte o prefixo do frame no nome de animação usado pelo Fighter e pelo JSON
        if (lowerName.StartsWith("idle_")) return "idle";
        if (lowerName.StartsWith("running_")) return "run";
        if (lowerName.StartsWith("jumping-")) return "jump";
        if (lowerName.StartsWith("falling-")) return "fall";
        if (lowerName.StartsWith("landing-")) return "land";
        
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
        
        if (!_animations.ContainsKey("idle"))
        {
            Logger.Warning($"Nenhum frame idle encontrado para {_characterName}");
        }
    }
    
    public Animation GetAnimation(string name)
    {
        if (_animations.TryGetValue(name, out Animation animation))
            return animation;
        
        // Uma vez por animação: as opcionais são procuradas a cada troca de estado
        if (Logger.Enabled && _reportedMissing.Add(name))
        {
            Logger.Warning($"{_characterName}: animação '{name}' não encontrada " +
                           $"(disponíveis: {string.Join(", ", _animations.Keys)})");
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
    
    public void Dispose()
    {
        _atlas?.Dispose();
    }
}