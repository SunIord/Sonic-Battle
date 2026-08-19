using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System;
using System.Collections.Generic;

namespace SonicBattleGame.Combat;

/// <summary>
/// Representa um fighter (personagem jogável) na luta.
/// </summary>
public class Fighter
{
    // Constantes de física
    private const float GRAVITY = 1500f;
    private const float JUMP_FORCE = -600f;
    private const float MOVE_SPEED = 300f;
    private const float GROUND_Y = 580f;
    
    // Estado
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public FighterState State { get; private set; }
    public bool FacingRight { get; set; } = true;
    public bool IsGrounded { get; private set; }
    
    // Visual - AGORA USANDO AnimatedSprite
    public AnimatedSprite AnimatedSprite { get; private set; }
    public CharacterData CharacterData { get; private set; }
    
    // Animação
    private FighterAnimations _animations;
    private bool _hasAnimations;
    private bool _isFallback;
    
    // Controle de mudança de cor
    private Texture2D _originalTexture;
    private Texture2D _shiftedTexture;
    private bool _isColorShifted = false;
    private GraphicsDevice _graphicsDevice;
    
    // Cache estático de texturas modificadas (compartilhado entre todos os fighters)
    private static Dictionary<string, Texture2D> _shiftedTexturesCache = new Dictionary<string, Texture2D>();
    
    // Timers de estado
    private float _stateTimer = 0f;
    private const float ATTACK_DURATION = 0.3f;
    private const float POSE_DURATION = 1.0f;
    private const float CROUCH_DURATION = 0.2f;
    private const float LANDING_DURATION = 0.3f;
    
    // Controle de animação de pulo
    private string _currentJumpAnimation = "jumping";
    
    public Fighter(CharacterData characterData, Vector2 startPosition, bool facingRight, GraphicsDevice graphicsDevice)
    {
        CharacterData = characterData;
        Position = startPosition;
        FacingRight = facingRight;
        State = FighterState.Idle;
        _graphicsDevice = graphicsDevice;
        
        // Tenta carregar animações
        _animations = new FighterAnimations(characterData.Name, graphicsDevice);
        _hasAnimations = _animations.HasAnimations();
        
        if (_hasAnimations)
        {
            // Cria o AnimatedSprite com a animação idle
            AnimatedSprite = _animations.CreateAnimatedSprite("idle");
            if (AnimatedSprite != null)
            {
                // Guarda a textura original
                _originalTexture = AnimatedSprite.Texture;
                _isFallback = false;
                AnimatedSprite.Scale = new Vector2(1f, 1f);
            }
            else
            {
                CreateFallback(graphicsDevice);
            }
        }
        else
        {
            CreateFallback(graphicsDevice);
        }
    }
    
    private void CreateFallback(GraphicsDevice graphicsDevice)
    {
        _isFallback = true;
        
        Texture2D pixel = new Texture2D(graphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
        
        // Cria um Sprite básico (não animado) como fallback
        var fallbackSprite = new Sprite(pixel, CharacterData.PreviewColor)
        {
            Scale = new Vector2(60, 80),
            Origin = new Vector2(30, 40) // Centro do retângulo
        };
        
        // Envolve em um AnimatedSprite para compatibilidade
        AnimatedSprite = new AnimatedSprite();
        AnimatedSprite.Texture = pixel;
        AnimatedSprite.Color = CharacterData.PreviewColor;
        AnimatedSprite.Scale = new Vector2(60, 80);
        AnimatedSprite.Origin = new Vector2(30, 40);
    }
    
    private Texture2D CreateColorShiftedTexture(Texture2D originalTexture)
    {
        if (originalTexture == null) return null;
        
        // Verifica se já existe no cache
        string cacheKey = $"{CharacterData.Name}_{originalTexture.GetHashCode()}";
        if (_shiftedTexturesCache.ContainsKey(cacheKey))
        {
            return _shiftedTexturesCache[cacheKey];
        }
        
        // Cria uma cópia da textura com pixels modificados
        Color[] originalPixels = new Color[originalTexture.Width * originalTexture.Height];
        originalTexture.GetData(originalPixels);
        
        Color[] shiftedPixels = new Color[originalPixels.Length];
        for (int i = 0; i < originalPixels.Length; i++)
        {
            if (originalPixels[i].A > 0) // Apenas pixels não transparentes
            {
                shiftedPixels[i] = ColorHelper.ApplyPlayer2ColorShift(originalPixels[i]);
            }
            else
            {
                shiftedPixels[i] = originalPixels[i];
            }
        }
        
        Texture2D shiftedTexture = new Texture2D(_graphicsDevice, 
            originalTexture.Width, originalTexture.Height);
        shiftedTexture.SetData(shiftedPixels);
        
        // Adiciona ao cache
        _shiftedTexturesCache[cacheKey] = shiftedTexture;
        
        return shiftedTexture;
    }
    
    public void Update(float deltaTime)
    {
        // Atualiza animação se tiver AnimatedSprite
        if (AnimatedSprite != null && _hasAnimations)
        {
            // Converte deltaTime para GameTime
            var gameTime = new GameTime(
                TimeSpan.Zero, // Não usamos TotalGameTime
                TimeSpan.FromSeconds(deltaTime) // ElapsedGameTime
            );
            
            AnimatedSprite.Update(gameTime);
        }
        
        // Atualiza timer de estado
        _stateTimer += deltaTime;
        
        // LÓGICA DE ANIMAÇÃO DE PULO (baseada na física) - CORRIGIDO
        if (State == FighterState.Jump)
        {
            // Detecta fase do pulo baseado na velocidade Y
            if (Velocity.Y < -50) // Subindo (valor menos restritivo)
            {
                SetJumpAnimation("jumping"); // CORRIGIDO: "jump" → "jumping"
            }
            else if (Velocity.Y > 50) // Descendo rápido  
            {
                SetJumpAnimation("falling"); // CORRIGIDO: "fall" → "falling"
            }
            else if (IsGrounded && _stateTimer < LANDING_DURATION)
            {
                SetJumpAnimation("landing"); // CORRIGIDO: "land" → "landing"
            }
        }
        
        // Retorna ao Idle após ataques/poses terminarem
        if (State == FighterState.AttackP || State == FighterState.AttackO)
        {
            if (_stateTimer >= ATTACK_DURATION)
            {
                SetState(FighterState.Idle);
            }
        }
        else if (State == FighterState.Pose)
        {
            if (_stateTimer >= POSE_DURATION)
            {
                SetState(FighterState.Idle);
            }
        }
        else if (State == FighterState.Crouch)
        {
            if (_stateTimer >= CROUCH_DURATION)
            {
                SetState(FighterState.Idle);
            }
        }
        
        // Aplica gravidade
        if (!IsGrounded)
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + GRAVITY * deltaTime);
        }
        
        // Aplica velocidade
        Position += Velocity * deltaTime;
        
        // Colisão com chão
        if (Position.Y >= GROUND_Y)
        {
            Position = new Vector2(Position.X, GROUND_Y);
            Velocity = new Vector2(Velocity.X, 0);
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
        
        // Atualiza direção do sprite
        if (AnimatedSprite != null)
        {
            AnimatedSprite.Effects = FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (AnimatedSprite != null)
        {
            AnimatedSprite.Draw(spriteBatch, Position);
        }
    }
    
    // Métodos de ação
    public void MoveLeft()
    {
        if (!CanMove()) return;
        
        Velocity = new Vector2(-MOVE_SPEED, Velocity.Y);
        FacingRight = false;
        
        if (IsGrounded)
            SetState(FighterState.Run);
    }
    
    public void MoveRight()
    {
        if (!CanMove()) return;
        
        Velocity = new Vector2(MOVE_SPEED, Velocity.Y);
        FacingRight = true;
        
        if (IsGrounded)
            SetState(FighterState.Run);
    }
    
    public void StopMoving()
    {
        if (State == FighterState.Run)
        {
            Velocity = new Vector2(0, Velocity.Y);
            SetState(FighterState.Idle);
        }
    }
    
    public void Jump()
    {
        if (!IsGrounded) return;
        if (!TrySetState(FighterState.Jump)) return;
        
        Velocity = new Vector2(Velocity.X, JUMP_FORCE);
        IsGrounded = false;
        _currentJumpAnimation = "jumping"; // CORRIGIDO: "jump" → "jumping"
    }
    
    public void Crouch()
    {
        if (!IsGrounded) return;
        if (TrySetState(FighterState.Crouch))
        {
            Velocity = new Vector2(0, Velocity.Y);
        }
    }
    
    public void Pose()
    {
        if (!IsGrounded) return;
        if (TrySetState(FighterState.Pose))
        {
            Velocity = new Vector2(0, Velocity.Y);
        }
    }
    
    public void AttackP()
    {
        if (TrySetState(FighterState.AttackP))
        {
            // No ar, mantém velocidade horizontal
            if (IsGrounded)
                Velocity = new Vector2(0, Velocity.Y);
        }
    }
    
    public void AttackO()
    {
        if (TrySetState(FighterState.AttackO))
        {
            if (IsGrounded)
                Velocity = new Vector2(0, Velocity.Y);
        }
    }
    
    // Sistema de estados com mutex (prioridade)
    private bool TrySetState(FighterState newState)
    {
        if (State.CanTransitionTo(newState))
        {
            SetState(newState);
            return true;
        }
        return false;
    }
    
    private void SetState(FighterState newState)
    {
        State = newState;
        _stateTimer = 0f;
        
        // Muda animação baseada no estado
        if (_hasAnimations && AnimatedSprite != null)
        {
            string animationName = GetAnimationNameForState(newState);
            var newAnimation = _animations.GetAnimation(animationName);
            if (newAnimation != null)
            {
                AnimatedSprite.Animation = newAnimation;
                AnimatedSprite.ResetAnimation();
            }
        }
    }
    
    private void SetJumpAnimation(string jumpPhase)
    {
        if (_currentJumpAnimation != jumpPhase && _hasAnimations && AnimatedSprite != null)
        {
            Console.WriteLine($"Tentando mudar animação de pulo para: {jumpPhase}");
            var newAnimation = _animations.GetAnimation(jumpPhase);
            if (newAnimation != null)
            {
                AnimatedSprite.Animation = newAnimation;
                AnimatedSprite.ResetAnimation();
                _currentJumpAnimation = jumpPhase;
                Console.WriteLine($"Animação alterada para: {jumpPhase}");
            }
            else
            {
                Console.WriteLine($"AVISO: Animação '{jumpPhase}' não encontrada!");
            }
        }
    }
    
    private string GetAnimationNameForState(FighterState state)
    {
        return state switch
        {
            // Como não existe animação de tudo, mantemos idle como fallback
            FighterState.Idle => "idle",
            FighterState.Run => "running",
            FighterState.Jump => _currentJumpAnimation, // Usa a fase atual do pulo
            FighterState.AttackP => "idle", // Futuro: "attack"
            FighterState.AttackO => "idle", // Futuro: "attack"
            FighterState.Pose => "idle",    // Futuro: "pose"
            _ => "idle"
        };
    }
    
    private bool CanMove()
    {
        // Não pode mover durante ataques, pose ou agachado
        return State != FighterState.AttackP &&
               State != FighterState.AttackO &&
               State != FighterState.Pose &&
               State != FighterState.Crouch;
    }
    
    /// <summary>
    /// Aplica mudança de cor (para P2 quando mesmo personagem).
    /// </summary>
    public void ApplyColorShift(bool apply)
    {
        if (AnimatedSprite == null) return;
        
        if (_isFallback)
        {
            // Para fallback (retângulo colorido), aplica cor sólida
            if (apply)
            {
                AnimatedSprite.Color = ColorHelper.ApplyPlayer2ColorShift(CharacterData.PreviewColor);
            }
            else
            {
                AnimatedSprite.Color = CharacterData.PreviewColor;
            }
        }
        else
        {
            // Para sprite com textura, troca a textura inteira
            if (apply && !_isColorShifted)
            {
                if (_shiftedTexture == null || _shiftedTexture.IsDisposed)
                {
                    _shiftedTexture = CreateColorShiftedTexture(_originalTexture);
                }
                
                AnimatedSprite.Texture = _shiftedTexture;
                AnimatedSprite.Color = Color.White; // Garante cor neutra
                _isColorShifted = true;
            }
            else if (!apply && _isColorShifted)
            {
                AnimatedSprite.Texture = _originalTexture;
                AnimatedSprite.Color = Color.White;
                _isColorShifted = false;
            }
        }
    }
    
    /// <summary>
    /// Limpa o cache de texturas modificadas (chamar quando o jogo terminar).
    /// </summary>
    public static void ClearTextureCache()
    {
        foreach (var texture in _shiftedTexturesCache.Values)
        {
            texture?.Dispose();
        }
        _shiftedTexturesCache.Clear();
    }
}