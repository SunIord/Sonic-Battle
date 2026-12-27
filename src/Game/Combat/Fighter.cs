using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.Combat;

/// <summary>
/// Representa um fighter (personagem jogável) na luta: movimento, estados e animação comuns a todos.
/// O que é exclusivo de um personagem fica no seu Moveset, nunca aqui.
/// É dono de suas texturas (atlas, versão recolorida e fallback).
/// </summary>
public class Fighter : IDisposable
{
    // Constantes de movimento (gravidade e chão ficam em Constants)
    private const float JUMP_FORCE = -600f;
    private const float MOVE_SPEED = 300f;
    
    // Estado
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public FighterState State { get; private set; }
    public bool FacingRight { get; set; } = true;
    public bool IsGrounded { get; private set; }
    
    // Visual
    public AnimatedSprite AnimatedSprite { get; private set; }
    public CharacterData CharacterData { get; private set; }
    
    // Golpes
    /// <summary>Golpe em andamento, ou null fora de um ataque.</summary>
    public Move CurrentMove { get; private set; }
    private Moveset _moveset;
    private bool _comboQueued = false;
    
    // Próximo golpe do combo, disponível por um instante depois que o anterior termina
    private Move _followUp;
    private FighterState _followUpState;
    private float _followUpTimer = 0f;
    private const float COMBO_WINDOW = 0.25f;
    
    // Animação
    private FighterAnimations _animations;
    private bool _hasAnimations;
    private bool _isFallback;
    
    // Controle de mudança de cor
    private Texture2D _originalTexture;
    private Texture2D _shiftedTexture;
    private Texture2D _fallbackTexture;
    private bool _isColorShifted = false;
    private GraphicsDevice _graphicsDevice;
    
    // Timers de estado
    private float _stateTimer = 0f;
    private float _landingTimer = 0f;
    private bool _isLanding = false;
    private bool _isAirAttack = false;
    private const float ATTACK_DURATION = 0.3f; // Usada quando não há animação de ataque
    private const float POSE_DURATION = 1.0f;
    private const float LANDING_DURATION = 0.3f;
    
    // Controle de animação de pulo
    private string _currentJumpAnimation = "jump";
    private string _lastJumpPhase = "";
    
    public Fighter(CharacterData characterData, Vector2 startPosition, bool facingRight, GraphicsDevice graphicsDevice)
    {
        CharacterData = characterData;
        Position = startPosition;
        FacingRight = facingRight;
        State = FighterState.Idle;
        IsGrounded = startPosition.Y >= Constants.GROUND_Y;
        _graphicsDevice = graphicsDevice;
        _moveset = characterData.CreateMoveset();
        
        _animations = new FighterAnimations(characterData.Name, graphicsDevice);
        _hasAnimations = _animations.HasAnimations();
        
        if (_hasAnimations)
        {
            AnimatedSprite = _animations.CreateAnimatedSprite("idle");
            if (AnimatedSprite != null)
            {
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
        // Sem isso, uma troca de estado aplicaria regiões do atlas sobre o pixel branco
        _hasAnimations = false;
        
        _fallbackTexture = new Texture2D(graphicsDevice, 1, 1);
        _fallbackTexture.SetData(new[] { Color.White });
        
        AnimatedSprite = new AnimatedSprite();
        AnimatedSprite.Texture = _fallbackTexture;
        AnimatedSprite.Color = CharacterData.PreviewColor;
        AnimatedSprite.Scale = new Vector2(60, 80);
        // Origin é em pixels da textura (1x1), antes da escala: 0.5 = centro do retângulo 60x80
        AnimatedSprite.Origin = new Vector2(0.5f, 0.5f);
    }
    
    public void Update(float deltaTime)
    {
        // Atualiza animação
        if (AnimatedSprite != null && _hasAnimations)
        {
            var gameTime = new GameTime(
                TimeSpan.Zero,
                TimeSpan.FromSeconds(deltaTime)
            );
            AnimatedSprite.Update(gameTime);
        }
        
        _stateTimer += deltaTime;
        
        if (_followUp != null)
        {
            _followUpTimer -= deltaTime;
            if (_followUpTimer <= 0f) _followUp = null;
        }
        
        // Retorna ao Idle após ataques/poses terminarem
        if (State == FighterState.AttackP || State == FighterState.AttackO)
        {
            if (_isAirAttack && IsGrounded)
            {
                // Tocou o chão durante o ataque aéreo: aterrissa em vez de terminar o golpe no solo
                _currentJumpAnimation = "land";
                SetState(FighterState.Jump);
            }
            else if (_comboQueued && CurrentMove.Next != null && CanChain())
            {
                StartMove(State, CurrentMove.Next);
            }
            else if (_stateTimer >= GetAttackDuration())
            {
                Move followUp = CurrentMove.Next;
                FighterState attackState = State;
                
                if (IsGrounded)
                {
                    SetState(FighterState.Idle);
                    
                    // Quem toca a tecla logo após o fim do golpe também continua o combo
                    _followUp = followUp;
                    _followUpState = attackState;
                    _followUpTimer = COMBO_WINDOW;
                }
                else
                {
                    // Ataque aéreo: retoma o pulo/queda em vez de ficar em idle no ar
                    _currentJumpAnimation = Velocity.Y < -50 ? "jump" : "fall";
                    SetState(FighterState.Jump);
                }
            }
        }
        else if (State == FighterState.Pose)
        {
            if (_stateTimer >= POSE_DURATION)
            {
                SetState(FighterState.Idle);
            }
        }
        
        // LÓGICA DE ANIMAÇÃO DE PULO
        if (State == FighterState.Jump)
        {
            string targetPhase = _currentJumpAnimation;
            
            if (Velocity.Y < -50)
            {
                targetPhase = "jump";
            }
            else if (Velocity.Y > 50)
            {
                targetPhase = "fall";
            }
            else if (IsGrounded && !_isLanding)
            {
                _isLanding = true;
                _landingTimer = 0f;
                targetPhase = "land";
            }
            
            if (targetPhase != _lastJumpPhase)
            {
                _lastJumpPhase = targetPhase;
                SetJumpAnimation(targetPhase);
            }
            
            if (_isLanding)
            {
                _landingTimer += deltaTime;
                
                if (_landingTimer >= LANDING_DURATION)
                {
                    _isLanding = false;
                    _lastJumpPhase = "";
                    SetState(FighterState.Idle);
                }
            }
        }
        
        // Aplica gravidade
        if (!IsGrounded)
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + Constants.GRAVITY * deltaTime);
        }
        
        _moveset.Update(this, deltaTime);
        
        Position += Velocity * deltaTime;
        
        if (Position.Y >= Constants.GROUND_Y)
        {
            Position = new Vector2(Position.X, Constants.GROUND_Y);
            Velocity = new Vector2(Velocity.X, 0);
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (AnimatedSprite != null)
        {
            AnimatedSprite.Effects = FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            
            // Desenha em pixel inteiro: em posição fracionada a filtragem linear mistura
            // pixels do frame vizinho no atlas. A física continua usando a posição exata.
            Vector2 drawPosition = new Vector2(MathF.Round(Position.X), MathF.Round(Position.Y));
            AnimatedSprite.Draw(spriteBatch, drawPosition);
        }
    }
    
    // Métodos de ação
    public void MoveLeft()
    {
        if (!CanMove()) return;
        
        Velocity = new Vector2(-MOVE_SPEED, Velocity.Y);
        FacingRight = false;
        
        // Só muda o estado se estiver no chão E não estiver correndo
        if (IsGrounded && State != FighterState.Run)
            SetState(FighterState.Run);
    }
    
    public void MoveRight()
    {
        if (!CanMove()) return;
        
        Velocity = new Vector2(MOVE_SPEED, Velocity.Y);
        FacingRight = true;
        
        // Só muda o estado se estiver no chão E não estiver correndo
        if (IsGrounded && State != FighterState.Run)
            SetState(FighterState.Run);
    }
    
    public void StopMoving()
    {
        // ✅ Sempre para o movimento horizontal, independente do estado
        Velocity = new Vector2(0, Velocity.Y);
        
        // Se estiver correndo no chão, volta para Idle
        if (State == FighterState.Run)
        {
            SetState(FighterState.Idle);
        }
    }
    
    public void Jump()
    {
        if (!IsGrounded) return;
        if (!TrySetState(FighterState.Jump)) return;
        
        Velocity = new Vector2(Velocity.X, JUMP_FORCE);
        IsGrounded = false;
        _currentJumpAnimation = "jump";
        _lastJumpPhase = "";
        _isLanding = false;
        _landingTimer = 0f;
    }
    
    public void Crouch()
    {
        if (!IsGrounded || State == FighterState.Crouch) return;
        if (TrySetState(FighterState.Crouch))
        {
            Velocity = new Vector2(0, Velocity.Y);
        }
    }
    
    public void StandUp()
    {
        if (State == FighterState.Crouch)
            SetState(FighterState.Idle);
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
        if (CanStartAttack(FighterState.AttackP))
            StartMove(FighterState.AttackP, TakeFollowUp(FighterState.AttackP) ?? _moveset.SelectAttackP(this));
    }
    
    public void AttackO()
    {
        if (CanStartAttack(FighterState.AttackO))
            StartMove(FighterState.AttackO, TakeFollowUp(FighterState.AttackO) ?? _moveset.SelectAttackO(this));
    }
    
    private bool CanStartAttack(FighterState attackState)
    {
        // Repetir a tecla não reinicia o golpe: pede o próximo do combo
        if (State == attackState)
        {
            _comboQueued = true;
            return false;
        }
        
        return State.CanTransitionTo(attackState);
    }
    
    private Move TakeFollowUp(FighterState attackState)
    {
        return attackState == _followUpState ? _followUp : null;
    }
    
    private bool CanChain()
    {
        // Sem a animação do golpe (asset ausente) o índice do frame não significa nada
        if (AnimatedSprite.Animation?.Name != CurrentMove.Animation)
            return _stateTimer >= ATTACK_DURATION;
        
        return AnimatedSprite.CurrentFrameIndex >= CurrentMove.ChainFrame || _stateTimer >= GetAttackDuration();
    }
    
    private void StartMove(FighterState attackState, Move move)
    {
        if (move == null) return;
        
        CurrentMove = move;
        SetState(attackState);
        
        if (IsGrounded)
            Velocity = new Vector2(0, Velocity.Y);
    }
    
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
        
        bool isAttack = newState == FighterState.AttackP || newState == FighterState.AttackO;
        _isAirAttack = isAttack && !IsGrounded;
        _comboQueued = false;
        _followUp = null;
        if (!isAttack) CurrentMove = null;
        
        if (newState != FighterState.Jump)
        {
            _isLanding = false;
            _landingTimer = 0f;
            _lastJumpPhase = "";
        }
        
        if (_hasAnimations && AnimatedSprite != null)
        {
            string animationName = GetAnimationNameForState(newState);
            // Animações de ataque e crouch são opcionais: sem elas, mantém o idle
            var newAnimation = _animations.GetAnimation(animationName) ?? _animations.GetAnimation("idle");
            if (newAnimation != null)
            {
                AnimatedSprite.Animation = newAnimation;
                AnimatedSprite.ResetAnimation();
            }
        }
    }
    
    private void SetJumpAnimation(string jumpPhase)
    {
        _currentJumpAnimation = jumpPhase;
        
        if (_hasAnimations && AnimatedSprite != null)
        {
            var newAnimation = _animations.GetAnimation(jumpPhase);
            if (newAnimation != null)
            {
                AnimatedSprite.Animation = newAnimation;
                AnimatedSprite.ResetAnimation();
            }
        }
    }
    
    private string GetAnimationNameForState(FighterState state)
    {
        return state switch
        {
            FighterState.Idle => "idle",
            FighterState.Run => "run",
            FighterState.Jump => _currentJumpAnimation,
            FighterState.AttackP => CurrentMove.Animation,
            FighterState.AttackO => CurrentMove.Animation,
            FighterState.Crouch => "crouch",
            FighterState.Pose => "idle",
            _ => "idle"
        };
    }
    
    /// <summary>
    /// O ataque dura exatamente uma execução da sua animação.
    /// </summary>
    private float GetAttackDuration()
    {
        Animation animation = AnimatedSprite?.Animation;
        if (animation == null || animation.Name != CurrentMove.Animation)
            return ATTACK_DURATION;
        
        return (float)animation.TotalDuration.TotalSeconds;
    }
    
    private bool CanMove()
    {
        return State != FighterState.AttackP &&
               State != FighterState.AttackO &&
               State != FighterState.Pose &&
               State != FighterState.Crouch;
    }
    
    public void ApplyColorShift(bool apply)
    {
        if (AnimatedSprite == null) return;
        
        if (_isFallback)
        {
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
            if (apply && !_isColorShifted)
            {
                _shiftedTexture ??= ColorHelper.ApplyColorShiftToTexture(_graphicsDevice, _originalTexture);
                
                AnimatedSprite.Texture = _shiftedTexture;
                AnimatedSprite.Color = Color.White;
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
    
    public void Dispose()
    {
        _shiftedTexture?.Dispose();
        _fallbackTexture?.Dispose();
        _animations?.Dispose();
    }
}