using SonicBattleGame.Combat;
using System;

namespace SonicBattleGame.Characters;

/// <summary>
/// Sonic: ganha velocidade aos poucos, desliza ao parar e freia para virar, derrapando se estava
/// correndo. No ar não embala: só conserva a velocidade com que pulou. As pernas acompanham a
/// velocidade real. Parado por muito tempo, fica entediado. Ainda não tem golpes próprios: usa os básicos.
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
    
    private bool _wasRunning;   // Correu há pouco: ainda derrapa, mesmo que a troca de teclas demore um instante
    private int _skidDirection; // Lado para onde vai virar, ou 0 se não está derrapando
    private float _idleTime;
    
    public override float GetMoveVelocity(Fighter fighter, int direction, float deltaTime)
    {
        float velocity = fighter.Velocity.X;
        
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
