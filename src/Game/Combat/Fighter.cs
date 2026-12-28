using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SonicBattleGame.Combat;

/// <summary>
/// Representa um fighter (personagem jogável) na luta: movimento, estados, vida e animação comuns a todos.
/// O que é exclusivo de um personagem fica no seu Moveset, nunca aqui.
/// É dono de suas texturas (atlas, versão recolorida e fallback).
/// </summary>
public class Fighter : IDisposable
{
    // Constantes de movimento (gravidade e chão ficam em Constants; a velocidade ao andar, no Moveset)
    private const float JUMP_FORCE = -600f;
    
    // KO: o último golpe derruba com pelo menos esta força, mesmo que seja um golpe leve
    private const float KO_MIN_PUSH = 180f;
    private const float KO_MIN_LIFT = 350f;
    private const float KO_FRICTION = 1500f; // Desaceleração (px/s²) deslizando no chão
    
    // Estado
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public FighterState State { get; private set; }
    public bool FacingRight { get; set; } = true;
    public bool IsGrounded { get; private set; }
    
    // Vida
    public const int MAX_HEALTH = 100;
    public int Health { get; private set; } = MAX_HEALTH;
    public bool IsKnockedOut => State == FighterState.KO || State == FighterState.Defeated;
    
    // Medidas do corpo, tiradas do idle. São fixas: se mudassem com o frame, a animação moveria o fighter
    /// <summary>Do pivô até o lado mais distante do desenho. Vale para os dois lados, para virar não deslocar.</summary>
    public float HalfWidth { get; private set; }
    /// <summary>Raio do tronco, que os oponentes não atravessam. Braços e espinhos podem se sobrepor.</summary>
    public float BodyRadius { get; private set; }
    
    /// <summary>
    /// Posição em pixels inteiros: em posição fracionada a filtragem linear mistura pixels do
    /// frame vizinho no atlas. O sprite e a colisão usam esta; a física, a Position exata.
    /// </summary>
    private Vector2 PixelPosition => new Vector2(MathF.Round(Position.X), MathF.Round(Position.Y));
    
    // Visual
    public AnimatedSprite AnimatedSprite { get; private set; }
    public CharacterData CharacterData { get; private set; }
    
    /// <summary>A animação atual não tem mais o que mostrar: já chegou ao último frame, ou é um loop.</summary>
    public bool IsAnimationOver => AnimatedSprite.Animation == null || AnimatedSprite.Animation.Loop || AnimatedSprite.IsFinished;
    
    /// <summary>Terminou o que estava fazendo: parado em pé, ou caído e imóvel depois do KO.</summary>
    public bool IsAtRest => State == FighterState.Idle ||
                            (State == FighterState.Defeated && Velocity.X == 0f && IsAnimationOver);
    
    // Golpes
    /// <summary>Execução do ataque em andamento, ou null fora de um ataque. Cada golpe iniciado cria outra.</summary>
    public AttackExecution CurrentAttack { get; private set; }
    /// <summary>Golpe em andamento, ou null fora de um ataque.</summary>
    public Move CurrentMove => CurrentAttack?.Move;
    /// <summary>Teclas pressionadas agora. Para o Moveset, em golpes que dependem de segurar ou soltar.</summary>
    public bool IsAttackOHeld { get; set; }
    public bool IsCrouchHeld { get; set; }
    public bool IsJumpHeld { get; set; }
    /// <summary>O round acabou e o teclado não vale mais. O Moveset deve encerrar golpes que esperariam o jogador.</summary>
    public bool IsInputReleased { get; set; }
    /// <summary>
    /// Para o Moveset: nada o atinge e os corpos não se empurram, então ele pode passar pelo oponente.
    /// Termina a cada troca de estado ou de golpe.
    /// </summary>
    public bool IsIntangible { get; set; }
    /// <summary>Com quem ele luta. Para o Moveset, em golpes que dependem de onde o oponente está.</summary>
    public Fighter Opponent { get; set; }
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
    
    // Reação a um golpe recebido
    private float _hitstunDuration = 0f;
    private float _knockbackSpeed = 0f;
    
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
        
        MeasureBody();
    }
    
    private void MeasureBody()
    {
        if (AnimatedSprite.Animation == null)
        {
            HalfWidth = AnimatedSprite.Width / 2f;
            BodyRadius = Math.Min(AnimatedSprite.Width, AnimatedSprite.Height) / 2f;
            return;
        }
        
        foreach (TextureRegion frame in AnimatedSprite.Animation.Frames)
        {
            HalfWidth = Math.Max(HalfWidth, Math.Max(frame.Origin.X, frame.Width - frame.Origin.X));
            
            if (frame.Hurtboxes == null)
            {
                // Mesma medida das hurtboxes padrão
                BodyRadius = Math.Max(BodyRadius, Math.Min(frame.Width, frame.Height) / 2f);
                continue;
            }
            
            foreach (Circle hurtbox in frame.Hurtboxes)
                BodyRadius = Math.Max(BodyRadius, hurtbox.Radius);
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
            else if (!CurrentMove.IsControlled && _stateTimer >= GetAttackDuration())
            {
                Move followUp = CurrentMove.Next;
                FighterState attackState = State;
                
                ReturnToNeutral();
                
                if (IsGrounded)
                {
                    // Quem toca a tecla logo após o fim do golpe também continua o combo
                    _followUp = followUp;
                    _followUpState = attackState;
                    _followUpTimer = COMBO_WINDOW;
                }
            }
        }
        else if (State == FighterState.Hurt)
        {
            if (_stateTimer >= _hitstunDuration)
            {
                Velocity = new Vector2(0, Velocity.Y);
                ReturnToNeutral();
            }
        }
        else if (State == FighterState.KO)
        {
            if (IsGrounded) SetState(FighterState.Defeated);
        }
        else if (State == FighterState.Idle)
        {
            // Terminou de se levantar
            if (AnimatedSprite.Animation?.Name == "stand_up" && AnimatedSprite.IsFinished)
                AnimatedSprite.Animation = _animations.GetAnimation("idle");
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
        
        // No hitstun é o empurrão que move o fighter: perde força até zerar junto com ele
        if (State == FighterState.Hurt)
            Velocity = new Vector2(_knockbackSpeed * (1f - _stateTimer / _hitstunDuration), Velocity.Y);
        else if (State == FighterState.Defeated)
            Velocity = new Vector2(Math.Sign(Velocity.X) * Math.Max(0f, Math.Abs(Velocity.X) - KO_FRICTION * deltaTime), Velocity.Y);
        
        Position += Velocity * deltaTime;
        
        // Parede: só o movimento horizontal acaba, inclusive o que restava do empurrão de um golpe
        float insideArena = ClampToArena(Position.X);
        if (insideArena != Position.X)
        {
            Position = new Vector2(insideArena, Position.Y);
            Velocity = new Vector2(0, Velocity.Y);
            _knockbackSpeed = 0f;
        }
        
        if (Position.Y >= Constants.GROUND_Y)
        {
            Position = new Vector2(Position.X, Constants.GROUND_Y);
            Velocity = new Vector2(Velocity.X, 0);
            IsGrounded = true;
        }
        else
        {
            IsGrounded = false;
            // Golpe que tirou o próprio fighter do chão também termina ao pousar
            if (CurrentMove != null) _isAirAttack = true;
        }
    }
    
    private float ClampToArena(float x)
    {
        return Math.Clamp(x, Constants.ARENA_LEFT + HalfWidth, Constants.ARENA_RIGHT - HalfWidth);
    }
    
    /// <summary>
    /// Desloca na horizontal sem mexer na velocidade nem no estado, até onde a arena permite.
    /// Retorna quanto andou de fato.
    /// </summary>
    public float Shift(float distance)
    {
        float x = ClampToArena(Position.X + distance);
        float moved = x - Position.X;
        Position = new Vector2(x, Position.Y);
        return moved;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (AnimatedSprite != null)
        {
            AnimatedSprite.Effects = FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            
            AnimatedSprite.Draw(spriteBatch, PixelPosition);
        }
    }
    
    // Colisão: sempre calculada a partir do frame atual, então nunca sobra de outra animação
    
    /// <summary>
    /// Áreas do corpo que podem ser atingidas, em coordenadas da tela. Vazio se intangível ou depois do KO.
    /// </summary>
    public IReadOnlyList<Circle> GetHurtboxes()
    {
        if (IsKnockedOut || IsIntangible) return Array.Empty<Circle>();
        
        return ToScreen(AnimatedSprite.CurrentFrame?.Hurtboxes) ?? GetDefaultHurtboxes();
    }
    
    /// <summary>
    /// Áreas que acertam o oponente neste frame, em coordenadas da tela. Vazio fora de um golpe
    /// e nos frames de preparação e recuperação.
    /// </summary>
    public IReadOnlyList<Circle> GetHitboxes()
    {
        if (CurrentMove == null) return Array.Empty<Circle>();
        
        return ToScreen(AnimatedSprite.CurrentFrame?.Hitboxes) ?? Array.Empty<Circle>();
    }
    
    private Circle[] ToScreen(IReadOnlyList<Circle> frameCircles)
    {
        if (frameCircles == null) return null;
        
        var circles = new Circle[frameCircles.Count];
        for (int i = 0; i < circles.Length; i++)
        {
            Vector2 fromPivot = (frameCircles[i].Center - AnimatedSprite.Origin) * AnimatedSprite.Scale;
            circles[i] = PlaceCircle(fromPivot, frameCircles[i].Radius * AnimatedSprite.Scale.X);
        }
        return circles;
    }
    
    /// <summary>
    /// Sem hurtboxes no JSON (ou sem sprites): dois círculos ao longo do lado maior do sprite.
    /// </summary>
    private Circle[] GetDefaultHurtboxes()
    {
        Vector2 size = new Vector2(AnimatedSprite.Width, AnimatedSprite.Height);
        Vector2 center = size / 2f - AnimatedSprite.Origin * AnimatedSprite.Scale;
        float radius = Math.Min(size.X, size.Y) / 2f;
        Vector2 spread = size / 2f - new Vector2(radius);
        
        return new[] { PlaceCircle(center - spread, radius), PlaceCircle(center + spread, radius) };
    }
    
    /// <summary>
    /// Posiciona um círculo em relação ao pivô, espelhando como o Sprite espelha o desenho.
    /// </summary>
    private Circle PlaceCircle(Vector2 fromPivot, float radius)
    {
        if (!FacingRight) fromPivot.X = -fromPivot.X;
        return new Circle(PixelPosition + fromPivot, radius);
    }
    
    /// <summary>
    /// Reduz a vida, sem passar de zero. Quem decide se um contato causa dano é a luta.
    /// </summary>
    public void TakeDamage(int damage)
    {
        Health = Math.Clamp(Health - damage, 0, MAX_HEALTH);
    }
    
    /// <summary>
    /// Reage a um golpe aceito: interrompe o que estava fazendo e fica sem controle por
    /// <paramref name="duration"/> segundos. O empurrão substitui a velocidade anterior.
    /// </summary>
    public void EnterHitstun(float duration, Vector2 knockback)
    {
        if (IsKnockedOut) return;
        
        SetState(FighterState.Hurt);
        
        _hitstunDuration = duration;
        _knockbackSpeed = knockback.X;
        Velocity = knockback;
        
        // Como no pulo: fora do chão, a gravidade assume e o traz de volta
        if (knockback.Y < 0)
            IsGrounded = false;
    }
    
    /// <summary>
    /// Golpe que zerou a vida: interrompe tudo e derruba o fighter, que fica no chão até o fim do round.
    /// </summary>
    public void KnockOut(Vector2 knockback)
    {
        if (IsKnockedOut) return;
        
        // Cai sempre de costas, de frente para o golpe que o derrubou
        if (knockback.X != 0f) FacingRight = knockback.X < 0f;
        
        float push = Math.Max(Math.Abs(knockback.X), KO_MIN_PUSH);
        Velocity = new Vector2(FacingRight ? -push : push, Math.Min(knockback.Y, -KO_MIN_LIFT));
        IsGrounded = false;
        SetState(FighterState.KO);
    }
    
    /// <summary>
    /// Comemora a vitória e fica na pose final. Sem animação própria, permanece no idle.
    /// </summary>
    public void Celebrate()
    {
        Velocity = new Vector2(0, Velocity.Y);
        SetState(FighterState.Victory);
    }
    
    /// <summary>
    /// Esquece o golpe que o jogador já tinha pedido como continuação do combo.
    /// </summary>
    public void CancelQueuedCombo()
    {
        _comboQueued = false;
        _followUp = null;
    }
    
    // Métodos de ação
    /// <summary>
    /// Anda, ou controla o pulo no ar ou um golpe com Move.IsControlled: -1 = esquerda, 1 = direita.
    /// </summary>
    public void Move(int direction, float deltaTime)
    {
        if (!CanMove()) return;
        
        Velocity = new Vector2(_moveset.GetMoveVelocity(this, direction, deltaTime), Velocity.Y);
        
        // Quem ainda desliza para o outro lado só vira depois de frear
        if (Velocity.X * direction >= 0f)
            FacingRight = direction > 0;
        
        // Só muda o estado se estiver no chão E não estiver correndo (nem em um golpe)
        if (IsGrounded && State != FighterState.Run && CurrentMove == null)
            SetState(FighterState.Run);
    }
    
    public void StopMoving(float deltaTime)
    {
        // Soltar as teclas não segura o empurrão de um golpe
        if (State == FighterState.Hurt || IsKnockedOut) return;
        
        // ✅ Fora isso, sempre para o movimento horizontal, independente do estado
        Velocity = new Vector2(_moveset.GetMoveVelocity(this, 0, deltaTime), Velocity.Y);
        
        // Se estava correndo no chão, volta para Idle quando parar de fato
        if (State == FighterState.Run && Velocity.X == 0f)
        {
            SetState(FighterState.Idle);
        }
    }
    
    /// <summary>
    /// Para o Moveset: troca a animação do estado atual e o seu ritmo (ver AnimatedSprite.PlaybackSpeed).
    /// Vale até a próxima troca de estado. Entre dois ciclos (loop), continua do mesmo ponto, sem recomeçar.
    /// Sem a animação, nada muda.
    /// </summary>
    public void SetAnimation(string name, float playbackSpeed = 1f)
    {
        if (!_hasAnimations) return;
        
        Animation current = AnimatedSprite.Animation;
        Animation next = _animations.GetAnimation(name);
        if (next == null) return;
        
        if (next != current)
        {
            int frame = current.Loop && next.Loop
                ? AnimatedSprite.CurrentFrameIndex * next.Frames.Count / current.Frames.Count
                : 0;
            AnimatedSprite.Animation = next;
            AnimatedSprite.GoToFrame(frame);
        }
        
        AnimatedSprite.PlaybackSpeed = playbackSpeed;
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
        if (State != FighterState.Crouch) return;
        
        SetState(FighterState.Idle);
        
        // Opcional, só visual: já é Idle, então qualquer tecla interrompe
        if (_hasAnimations && _animations.GetAnimationNames().Contains("stand_up"))
            AnimatedSprite.Animation = _animations.GetAnimation("stand_up");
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
        
        CurrentAttack = new AttackExecution(this, move);
        SetState(attackState);
        
        if (IsGrounded)
            Velocity = new Vector2(0, Velocity.Y);
    }
    
    /// <summary>
    /// Para o Moveset: emenda outro golpe no atual, sem depender da tecla. É uma nova execução, que pode acertar de novo.
    /// </summary>
    public void ChangeMove(Move next)
    {
        if (CurrentMove != null) StartMove(State, next);
    }
    
    /// <summary>
    /// Para o Moveset: encerra o golpe atual (ver Move.IsControlled).
    /// </summary>
    public void EndMove()
    {
        if (CurrentMove != null) ReturnToNeutral();
    }
    
    /// <summary>
    /// Fim de um golpe ou de um hitstun: parado no chão, ou de volta ao pulo/queda se estiver no ar.
    /// </summary>
    private void ReturnToNeutral()
    {
        if (IsGrounded)
        {
            SetState(FighterState.Idle);
        }
        else
        {
            _currentJumpAnimation = Velocity.Y < -50 ? "jump" : "fall";
            SetState(FighterState.Jump);
        }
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
        CancelQueuedCombo();
        if (!isAttack) CurrentAttack = null;
        IsIntangible = false;
        AnimatedSprite.PlaybackSpeed = 1f;
        
        if (newState != FighterState.Jump)
        {
            _isLanding = false;
            _landingTimer = 0f;
            _lastJumpPhase = "";
        }
        
        if (_hasAnimations && AnimatedSprite != null)
        {
            string animationName = GetAnimationNameForState(newState);
            var newAnimation = _animations.GetAnimation(animationName);
            
            // Só o idle é obrigatório: sem a animação própria, o KO usa a de golpe recebido e o resto, o idle
            if (newAnimation == null && IsKnockedOut)
                newAnimation = _animations.GetAnimation("hurt");
            newAnimation ??= _animations.GetAnimation("idle");
            
            if (newAnimation != null)
            {
                AnimatedSprite.Animation = newAnimation;
                AnimatedSprite.ResetAnimation();
            }
        }
        
        // Derrota genérica, para quem não tem a animação: deita o próprio sprite, de costas
        if (newState == FighterState.Defeated && AnimatedSprite.Animation?.Name != "defeated")
            AnimatedSprite.Rotation = FacingRight ? -MathHelper.PiOver2 : MathHelper.PiOver2;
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
            FighterState.Hurt => "hurt",
            FighterState.KO => "ko_fall",
            FighterState.Defeated => "defeated",
            FighterState.Victory => "victory",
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
        return State == FighterState.Idle || State == FighterState.Run || State == FighterState.Jump
               || CurrentMove?.IsControlled == true;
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