using SonicBattleGame.Combat;
using System;

namespace SonicBattleGame.Characters;

/// <summary>
/// Base de quem corre embalando: ganha velocidade aos poucos, desliza ao parar e freia para virar,
/// derrapando se estava correndo. No ar não embala: só conserva a velocidade com que pulou.
/// Cada personagem define os números no construtor; velocidades em px/s, acelerações em px/s².
/// </summary>
public abstract class RunnerMoveset : Moveset
{
    // Aceleração: arranca rápido, para os passos curtos responderem, e depois embala
    protected float MaxSpeed { get; init; }
    protected float StartAcceleration { get; init; }
    protected float RunAcceleration { get; init; }
    protected float StartSpeed { get; init; } // Até aqui vale StartAcceleration
    
    // No ar, a direção só leva até aqui: quem pula parado pousa devagar e embala no chão
    protected float AirSpeed { get; init; }
    
    protected float Friction { get; init; } // Desaceleração ao soltar a tecla
    protected float Brake { get; init; }    // Desaceleração ao inverter a direção
    
    // Inverter correndo derrapa: um toque basta, e ele sempre termina parado e virado para o novo lado
    protected float Skid { get; init; } // Freia menos que Brake, para a derrapagem aparecer
    protected float SkidFrom { get; init; }
    protected float SkidTurnBelow { get; init; } // Daqui até parar, vira o corpo
    
    // Duas velocidades de troca: com uma só, a animação piscaria perto dela
    protected float RunAnimationFrom { get; init; }
    protected float WalkAnimationBelow { get; init; }
    
    // Velocidade em que os tempos do JSON estão certos: na caminhada, a do pé que não escorrega no chão
    protected float WalkAnimationSpeed { get; init; }
    private const float MIN_PLAYBACK = 0.5f; // Quase parado, as pernas ainda se mexem
    
    /// <summary>Segundos parado até tocar "bored" e depois repetir "bored_loop". Sem definir, nunca.</summary>
    protected float BoredAfter { get; init; } = float.PositiveInfinity;
    
    /// <summary>Freando para virar.</summary>
    protected bool IsSkidding => _skidDirection != 0;
    
    /// <summary>Nenhuma direção pressionada: se ainda se move, está deslizando até parar.</summary>
    protected bool IsCoasting { get; private set; }
    
    private bool _wasRunning;   // Correu há pouco: ainda derrapa, mesmo que a troca de teclas demore um instante
    private int _skidDirection; // Lado para onde vai virar, ou 0 se não está derrapando
    private float _idleTime;
    
    public override float GetMoveVelocity(Fighter fighter, int direction, float deltaTime)
    {
        float velocity = fighter.Velocity.X;
        float speed = Math.Abs(velocity);
        bool reversing = velocity * direction < 0f;
        IsCoasting = direction == 0;
        
        if (speed >= SkidFrom) _wasRunning = true;
        else if (speed < SkidTurnBelow) _wasRunning = false;
        
        if (!fighter.IsGrounded || (direction != 0 && !reversing))
            _skidDirection = 0;
        else if (reversing && _wasRunning)
            _skidDirection = direction;
        
        if (_skidDirection != 0)
            return Approach(velocity, 0f, Skid * deltaTime);
        
        if (direction == 0)
            return Approach(velocity, 0f, Friction * deltaTime);
        
        if (reversing)
            return Approach(velocity, 0f, Brake * deltaTime);
        
        if (!fighter.IsGrounded && speed >= AirSpeed)
            return velocity;
        
        float maxSpeed = fighter.IsGrounded ? MaxSpeed : AirSpeed;
        float acceleration = speed < StartSpeed ? StartAcceleration : RunAcceleration;
        return Approach(velocity, direction * maxSpeed, acceleration * deltaTime);
    }
    
    public override void Update(Fighter fighter, float deltaTime)
    {
        _idleTime = fighter.State == FighterState.Idle ? _idleTime + deltaTime : 0f;
        
        if (fighter.State == FighterState.Run)
        {
            float speed = Math.Abs(fighter.Velocity.X);
            
            if (_skidDirection != 0 && speed > 0f)
                fighter.SetAnimation(speed >= SkidTurnBelow ? "brake" : "brake_turn");
            else
                UpdateRunAnimation(fighter, speed);
        }
        else
        {
            EndSkid(fighter);
        }
        
        if (_idleTime >= BoredAfter)
        {
            // A abertura toca uma vez; depois, só o trecho final se repete
            string current = fighter.AnimatedSprite.Animation?.Name;
            if (current == "bored" && fighter.IsAnimationOver)
                fighter.SetAnimation("bored_loop");
            else if (current == "idle")
                fighter.SetAnimation("bored");
        }
    }
    
    /// <summary>
    /// Animação de quem está no estado Run sem derrapar: as pernas acompanham a velocidade real.
    /// </summary>
    protected virtual void UpdateRunAnimation(Fighter fighter, float speed)
    {
        bool wasRunning = fighter.AnimatedSprite.Animation?.Name == "run";
        
        if (speed >= (wasRunning ? WalkAnimationBelow : RunAnimationFrom))
            fighter.SetAnimation("run", speed / MaxSpeed);
        else
            fighter.SetAnimation("walk", Math.Max(MIN_PLAYBACK, speed / WalkAnimationSpeed));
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
    
    protected static float Approach(float value, float target, float step)
    {
        return value < target ? Math.Min(value + step, target) : Math.Max(value - step, target);
    }
}