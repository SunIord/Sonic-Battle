using Microsoft.Xna.Framework;
using SonicBattleGame.Combat;
using System;

namespace SonicBattleGame.Characters;

/// <summary>
/// Sonic: ganha velocidade aos poucos, desliza ao parar e freia para virar, derrapando se estava
/// correndo. No ar não embala: só conserva a velocidade com que pulou. As pernas acompanham a
/// velocidade real. Parado por muito tempo, fica entediado.
/// Golpes: combo de três no chão, giro na corrida, chutes para cima e no ar, e o Spin Dash.
/// </summary>
public class SonicMoveset : Moveset
{
    private const float MAX_SPEED = 440f;
    
    // Aceleração (px/s²): arranca rápido, para os passos curtos responderem, e depois embala
    private const float START_ACCELERATION = 2400f;
    private const float RUN_ACCELERATION = 800f;
    private const float START_SPEED = 200f; // Até aqui vale START_ACCELERATION
    
    // No ar, a direção só leva até aqui: quem pula parado pousa devagar e embala no chão
    private const float AIR_SPEED = 150f;
    
    private const float FRICTION = 1800f; // Desaceleração (px/s²) ao soltar a tecla
    private const float BRAKE = 3000f;    // Desaceleração (px/s²) ao inverter a direção
    
    // Inverter correndo derrapa: um toque basta, e ele sempre termina parado e virado para o novo lado.
    // Limites de Sonic Advance (3 e 1,5 px por frame) na escala deste jogo
    private const float SKID = 1000f; // Freia menos que BRAKE, para a derrapagem aparecer
    private const float SKID_FROM = 360f;
    private const float SKID_TURN_BELOW = 180f; // Daqui até parar, vira o corpo
    
    private const float BORED_AFTER = 6f; // Segundos parado, como em Sonic Advance
    
    // Duas velocidades de troca: com uma só, a animação piscaria perto dela
    private const float RUN_ANIMATION_FROM = 360f;
    private const float WALK_ANIMATION_BELOW = 320f;
    
    // Velocidade em que os tempos do JSON estão certos: na caminhada, a do pé que não escorrega no chão
    private const float WALK_ANIMATION_SPEED = 140f;
    private const float RUN_ANIMATION_SPEED = MAX_SPEED;
    private const float MIN_PLAYBACK = 0.5f; // Quase parado, as pernas ainda se mexem
    
    // Combo da tecla P: Punch -> Kick -> Top Kick. Mais rápido e mais fraco que o do Knuckles
    // Top Kick e Updraft atordoam por menos tempo do que levam para terminar: com mais, prenderiam
    // para sempre quem está no canto, onde o empurrão não afasta
    private static readonly Move TopKick = new Move("Top Kick", "attack_top_kick", 8)
        { Hitstun = 0.38f, Knockback = 260f, Lift = 300f };
    private static readonly Move Kick = new Move("Sonic Kick", "attack_kick", 5, TopKick, 4)
        { Hitstun = 0.4f, Knockback = 30f };
    private static readonly Move Punch = new Move("Sonic Punch", "attack_punch", 4, Kick, 4)
        { Hitstun = 0.35f, Knockback = 30f };
    
    private static readonly Move Flare = new Move("Sonic Flare", "attack_flare", 15)
        { Hitstun = 0.55f, Knockback = 420f, Lift = 200f };
    private static readonly Move Windmill = new Move("Windmill", "attack_windmill", 9)
        { Hitstun = 0.4f, Knockback = 300f, Lift = 120f };
    private static readonly Move Updraft = new Move("Sonic Updraft", "attack_updraft", 10)
        { Hitstun = 0.38f, Knockback = 60f, Lift = 460f };
    private static readonly Move Rocket = new Move("Sonic Rocket", "attack_rocket", 7)
        { Hitstun = 0.35f, Knockback = 200f, Lift = 100f };
    private static readonly Move Eagle = new Move("Sonic Eagle", "attack_eagle", 10)
        { Hitstun = 0.45f, Knockback = 280f, Lift = 120f };
    
    private const float WINDMILL_MIN_SPEED = 250f; // Mesmo saindo da caminhada, o giro avança
    private const float WINDMILL_BRAKE = 600f;
    private float _windmillSpeed;
    
    // Spin Dash: carrega com S ou O segurados e dispara quando os dois estão soltos. Segurar O carrega
    // aos poucos; cada toque em O dá um impulso extra, como em Sonic Advance. A carga vira impulso (px/s), que se gasta rolando:
    // quanto maior, mais rápido, mais longe e com mais força para virar ele rola
    private const float SPIN_CHARGE_TIME = 1f; // Segundos até a carga máxima, só segurando
    private const float SPIN_REV = 0.25f;      // Carga de cada toque: quatro completam, como no original
    private const float SPIN_MIN_POWER = 300f;
    private const float SPIN_MAX_POWER = 880f;
    private const float SPIN_DECAY = 380f;     // Impulso perdido por segundo
    private const float SPIN_END_POWER = 150f; // Abaixo disso, para de rolar
    private const float SPIN_STEERING = 4f;    // Aceleração (px/s²) por px/s de impulso
    
    private static readonly Move SpinCharge = new Move("Spin Dash Charge", "spin_charge", 0) { IsControlled = true };
    
    private float _spinCharge; // 0 a 1
    private bool _spinKeyWasHeld;
    private float _spinPower;
    private bool _spinFacingRight;
    private Move _spinDash;    // O disparo atual: dano e reação dependem da carga
    
    private bool _wasRunning;   // Correu há pouco: ainda derrapa, mesmo que a troca de teclas demore um instante
    private int _skidDirection; // Lado para onde vai virar, ou 0 se não está derrapando
    private float _idleTime;
    
    public override Move SelectAttackP(Fighter fighter)
    {
        if (!fighter.IsGrounded) return Rocket;
        if (fighter.State == FighterState.Crouch) return Updraft;
        
        // Derrapando ele já está se virando: golpeia parado, para o novo lado
        if (fighter.State != FighterState.Run || _skidDirection != 0) return Punch;
        
        _windmillSpeed = Math.Max(WINDMILL_MIN_SPEED, Math.Abs(fighter.Velocity.X));
        return Windmill;
    }
    
    public override Move SelectAttackO(Fighter fighter)
    {
        if (!fighter.IsGrounded) return Eagle;
        if (fighter.State != FighterState.Crouch) return Flare;
        
        _spinCharge = 0f;
        _spinKeyWasHeld = true; // O toque que começou o golpe não conta como impulso
        return SpinCharge;
    }
    
    public override float GetMoveVelocity(Fighter fighter, int direction, float deltaTime)
    {
        float velocity = fighter.Velocity.X;
        
        // Carregando, as direções só escolhem para onde ele vai sair
        if (fighter.CurrentMove == SpinCharge) return 0f;
        
        if (IsSpinning(fighter))
        {
            // Sem tecla, segue para onde está virado
            if (direction == 0) direction = fighter.FacingRight ? 1 : -1;
            return Approach(velocity, direction * _spinPower, SPIN_STEERING * _spinPower * deltaTime);
        }
        
        float speed = Math.Abs(velocity);
        bool reversing = velocity * direction < 0f;
        
        if (speed >= SKID_FROM) _wasRunning = true;
        else if (speed < SKID_TURN_BELOW) _wasRunning = false;
        
        if (!fighter.IsGrounded || (direction != 0 && !reversing))
            _skidDirection = 0;
        else if (reversing && _wasRunning)
            _skidDirection = direction;
        
        if (_skidDirection != 0)
            return Approach(velocity, 0f, SKID * deltaTime);
        
        if (direction == 0)
            return Approach(velocity, 0f, FRICTION * deltaTime);
        
        if (reversing)
            return Approach(velocity, 0f, BRAKE * deltaTime);
        
        if (!fighter.IsGrounded && speed >= AIR_SPEED)
            return velocity;
        
        float maxSpeed = fighter.IsGrounded ? MAX_SPEED : AIR_SPEED;
        float acceleration = speed < START_SPEED ? START_ACCELERATION : RUN_ACCELERATION;
        return Approach(velocity, direction * maxSpeed, acceleration * deltaTime);
    }
    
    public override void Update(Fighter fighter, float deltaTime)
    {
        if (fighter.CurrentMove == SpinCharge)
            UpdateSpinCharge(fighter, deltaTime);
        else if (IsSpinning(fighter))
            UpdateSpinDash(fighter, deltaTime);
        else if (fighter.CurrentMove == Windmill)
        {
            _windmillSpeed = Math.Max(0f, _windmillSpeed - WINDMILL_BRAKE * deltaTime);
            fighter.Velocity = new Vector2(fighter.FacingRight ? _windmillSpeed : -_windmillSpeed, fighter.Velocity.Y);
        }
        
        _idleTime = fighter.State == FighterState.Idle ? _idleTime + deltaTime : 0f;
        
        if (fighter.State == FighterState.Run)
            UpdateRunAnimation(fighter);
        else
            EndSkid(fighter);
        
        if (_idleTime >= BORED_AFTER)
        {
            // A abertura toca uma vez; depois, só o trecho final se repete
            string current = fighter.AnimatedSprite.Animation?.Name;
            if (current == "bored" && fighter.IsAnimationOver)
                fighter.SetAnimation("bored_loop");
            else if (current == "idle")
                fighter.SetAnimation("bored");
        }
    }
    
    private bool IsSpinning(Fighter fighter)
    {
        return _spinDash != null && fighter.CurrentMove == _spinDash;
    }
    
    private void UpdateSpinCharge(Fighter fighter, float deltaTime)
    {
        bool pressed = fighter.IsAttackOHeld && !_spinKeyWasHeld;
        _spinKeyWasHeld = fighter.IsAttackOHeld;
        
        if (fighter.IsAttackOHeld || fighter.IsCrouchHeld)
        {
            if (pressed)
                _spinCharge += SPIN_REV;
            else if (fighter.IsAttackOHeld)
                _spinCharge += deltaTime / SPIN_CHARGE_TIME;
            _spinCharge = Math.Min(1f, _spinCharge);
            
            // Cada toque estica a bola uma vez; com a carga completa, ela fica esticando sem parar
            if (pressed)
            {
                fighter.SetAnimation("spin_rev");
                fighter.AnimatedSprite.ResetAnimation();
            }
            else if (fighter.AnimatedSprite.Animation?.Name != "spin_rev" || fighter.IsAnimationOver)
            {
                fighter.SetAnimation(_spinCharge < 1f ? "spin_charge" : "spin_charge_full", 1f + _spinCharge);
            }
            return;
        }
        
        _spinPower = MathHelper.Lerp(SPIN_MIN_POWER, SPIN_MAX_POWER, _spinCharge);
        
        // Carga alta joga para cima e afasta pouco: dá para passar por baixo, voltar e acertar de novo
        _spinDash = new Move("Spin Dash", "spin_dash", (int)MathF.Round(MathHelper.Lerp(6f, 10f, _spinCharge)))
        {
            IsControlled = true,
            Hitstun = MathHelper.Lerp(0.35f, 0.6f, _spinCharge),
            Knockback = MathHelper.Lerp(220f, 80f, _spinCharge),
            Lift = MathHelper.Lerp(200f, 420f, _spinCharge)
        };
        
        Roll(fighter, fighter.FacingRight ? _spinPower : -_spinPower);
    }
    
    /// <summary>
    /// Começa a rolar, ou recomeça depois de dar a volta: cada passada é um golpe novo, que acerta uma vez.
    /// </summary>
    private void Roll(Fighter fighter, float velocity)
    {
        fighter.ChangeMove(_spinDash);
        fighter.Velocity = new Vector2(velocity, fighter.Velocity.Y);
        _spinFacingRight = fighter.FacingRight;
    }
    
    private void UpdateSpinDash(Fighter fighter, float deltaTime)
    {
        _spinPower -= SPIN_DECAY * deltaTime;
        
        if (_spinPower <= SPIN_END_POWER)
        {
            fighter.EndMove();
            return;
        }
        
        // Sem impulso suficiente, a volta não vira outro golpe
        if (fighter.FacingRight != _spinFacingRight && _spinPower >= SPIN_MIN_POWER)
            Roll(fighter, fighter.Velocity.X);
        
        fighter.SetAnimation("spin_dash", 0.5f + _spinPower / SPIN_MAX_POWER);
    }
    
    /// <summary>
    /// A derrapagem acabou (parou, agachou ou atacou): fica virado para o novo lado.
    /// Pular ou ser atingido só a interrompe.
    /// </summary>
    private void EndSkid(Fighter fighter)
    {
        if (_skidDirection != 0 && fighter.State != FighterState.Jump
            && fighter.State != FighterState.Hurt && !fighter.IsKnockedOut)
            fighter.FacingRight = _skidDirection > 0;
        
        _skidDirection = 0;
    }
    
    private void UpdateRunAnimation(Fighter fighter)
    {
        float speed = Math.Abs(fighter.Velocity.X);
        
        if (_skidDirection != 0 && speed > 0f)
        {
            fighter.SetAnimation(speed >= SKID_TURN_BELOW ? "brake" : "brake_turn");
            return;
        }
        
        bool wasRunning = fighter.AnimatedSprite.Animation?.Name == "run";
        
        if (speed >= (wasRunning ? WALK_ANIMATION_BELOW : RUN_ANIMATION_FROM))
            fighter.SetAnimation("run", speed / RUN_ANIMATION_SPEED);
        else
            fighter.SetAnimation("walk", Math.Max(MIN_PLAYBACK, speed / WALK_ANIMATION_SPEED));
    }
    
    private static float Approach(float value, float target, float step)
    {
        return value < target ? Math.Min(value + step, target) : Math.Max(value - step, target);
    }
}
