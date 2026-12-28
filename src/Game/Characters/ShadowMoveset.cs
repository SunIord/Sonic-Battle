using Microsoft.Xna.Framework;
using SonicBattleGame.Combat;
using System;

namespace SonicBattleGame.Characters;

/// <summary>
/// Shadow: patina com os jatos dos sapatos. Quase tão rápido quanto o Sonic, embala mais cedo,
/// mas desliza mais para parar, com os jatos virados para a frente.
/// Agachar + O o teleporta, no chão ou no ar: some, atravessa o oponente e reaparece virado para ele.
/// </summary>
public class ShadowMoveset : RunnerMoveset
{
    private const float STOP_ANIMATION_FROM = 200f; // Mais devagar que isso, para sem usar os jatos
    
    // Golpes
    private static readonly Move BackKick = new Move("Shadow Back Kick", "attack_back_kick", 9)
        { Hitstun = 0.36f, Knockback = 260f, Lift = 220f };
    private static readonly Move Kick = new Move("Shadow Kick", "attack_kick", 5, BackKick, 5)
        { Hitstun = 0.42f, Knockback = 30f };
    private static readonly Move Chop = new Move("Shadow Chop", "attack_chop", 4, Kick, 4)
        { Hitstun = 0.35f, Knockback = 30f };
    
    // A energia cobre os dois lados
    private static readonly Move Nightmare = new Move("Chaos Nightmare", "attack_nightmare", 14)
        { Hitstun = 0.5f, Knockback = 400f, Lift = 180f };
    private static readonly Move Slider = new Move("Shadow Slider", "attack_slider", 9)
        { Hitstun = 0.4f, Knockback = 260f, Lift = 120f };
    private static readonly Move Upper = new Move("Chaos Upper", "attack_upper", 11)
        { Hitstun = 0.4f, Knockback = 80f, Lift = 430f };
    private static readonly Move Rocket = new Move("Shadow Rocket", "attack_rocket", 7)
        { Hitstun = 0.35f, Knockback = 180f, Lift = 100f };
    private static readonly Move Eagle = new Move("Shadow Eagle", "attack_eagle", 10)
        { Hitstun = 0.4f, Knockback = 200f };
    
    private const float SLIDER_MIN_SPEED = 340f; // Mesmo saindo do impulso, ele avança
    private const float SLIDER_BRAKE = 620f;
    private float _sliderSpeed;
    
    // Depois de armar o chute (primeiro frame, parado no ar), mergulha na diagonal até o chão
    private static readonly Vector2 EagleDive = new Vector2(340f, 420f);
    
    // Teleporte: agachar + O. As setas escolhem o lado até ele sumir; sem elas, vai para a frente
    private const float TELEPORT_DISTANCE = 240f;
    private const float TELEPORT_COOLDOWN = 1f; // Contado do início; o teleporte inteiro dura 0,5 s
    private const int VANISHED_FROM_FRAME = 2;  // Antes disso ainda pode ser atingido
    private const int APPEARED_FROM_FRAME = 2;  // Daqui em diante pode ser atingido de novo
    
    // Quem aperta O um instante antes de agachar também se teleporta, em vez de atacar
    private const float TELEPORT_KEY_TOLERANCE = 0.1f;
    
    private static readonly Move Vanish = new Move("Teleport", "teleport", 0) { IsControlled = true };
    private static readonly Move Appear = new Move("Teleport", "teleport_appear", 0);
    private static readonly Move AirVanish = new Move("Air Teleport", "teleport_air", 0) { IsControlled = true };
    private static readonly Move AirAppear = new Move("Air Teleport", "teleport_air_appear", 0);
    
    private int _teleportDirection;
    private float _timeSinceTeleport = TELEPORT_COOLDOWN;
    private bool _hasAirTeleported; // Uma vez por pulo
    private float _timeSinceO;
    
    public ShadowMoveset()
    {
        MaxSpeed = 420f;
        StartAcceleration = 1800f;
        RunAcceleration = 1100f;
        StartSpeed = 220f;
        AirSpeed = 160f;
        Friction = 1300f;
        Brake = 2600f;
        
        Skid = 1000f;
        SkidFrom = 340f;
        SkidTurnBelow = 170f;
        
        // Ele não caminha: "walk" é só o impulso antes de os jatos acenderem
        RunAnimationFrom = 180f;
        WalkAnimationBelow = 140f;
        WalkAnimationSpeed = 140f;
    }
    
    public override Move SelectAttackP(Fighter fighter)
    {
        if (!fighter.IsGrounded) return Rocket;
        if (fighter.State == FighterState.Crouch) return Upper;
        
        if (fighter.State == FighterState.Run && !IsSkidding && !IsCoasting)
        {
            _sliderSpeed = Math.Max(SLIDER_MIN_SPEED, Math.Abs(fighter.Velocity.X));
            return Slider;
        }
        
        return Chop;
    }
    
    public override Move SelectAttackO(Fighter fighter)
    {
        _timeSinceO = 0f;
        
        // Sem poder se teleportar ainda, agachar + O não vira outro golpe por engano
        if (fighter.IsCrouchHeld)
            return CanTeleport(fighter) ? StartTeleport(fighter) : null;
        
        return fighter.IsGrounded ? Nightmare : Eagle;
    }
    
    public override float GetMoveVelocity(Fighter fighter, int direction, float deltaTime)
    {
        if (IsVanishing(fighter))
        {
            if (direction != 0) _teleportDirection = direction;
            return 0f;
        }
        
        return base.GetMoveVelocity(fighter, direction, deltaTime);
    }
    
    public override void Update(Fighter fighter, float deltaTime)
    {
        _timeSinceO += deltaTime;
        _timeSinceTeleport += deltaTime;
        
        if ((fighter.CurrentMove == Nightmare || fighter.CurrentMove == Eagle)
            && _timeSinceO <= TELEPORT_KEY_TOLERANCE && fighter.IsCrouchHeld && CanTeleport(fighter))
            fighter.ChangeMove(StartTeleport(fighter));
        
        if (IsVanishing(fighter))
            UpdateVanishing(fighter);
        else if (fighter.CurrentMove == Appear || fighter.CurrentMove == AirAppear)
            HoldTeleport(fighter, fighter.AnimatedSprite.CurrentFrameIndex < APPEARED_FROM_FRAME);
        else if (fighter.IsGrounded)
            _hasAirTeleported = false;
        
        if (fighter.CurrentMove == Slider)
        {
            _sliderSpeed = Math.Max(0f, _sliderSpeed - SLIDER_BRAKE * deltaTime);
            fighter.Velocity = new Vector2(fighter.FacingRight ? _sliderSpeed : -_sliderSpeed, fighter.Velocity.Y);
        }
        else if (fighter.CurrentMove == Eagle)
        {
            bool isDiving = fighter.AnimatedSprite.CurrentFrameIndex > 0;
            float side = fighter.FacingRight ? 1f : -1f;
            fighter.Velocity = isDiving ? new Vector2(side * EagleDive.X, EagleDive.Y) : Vector2.Zero;
        }
        
        base.Update(fighter, deltaTime);
    }
    
    private bool CanTeleport(Fighter fighter)
    {
        return _timeSinceTeleport >= TELEPORT_COOLDOWN && (fighter.IsGrounded || !_hasAirTeleported);
    }
    
    private static bool IsVanishing(Fighter fighter)
    {
        return fighter.CurrentMove == Vanish || fighter.CurrentMove == AirVanish;
    }
    
    private Move StartTeleport(Fighter fighter)
    {
        _timeSinceTeleport = 0f;
        _hasAirTeleported = !fighter.IsGrounded;
        _teleportDirection = fighter.FacingRight ? 1 : -1;
        return fighter.IsGrounded ? Vanish : AirVanish;
    }
    
    private void UpdateVanishing(Fighter fighter)
    {
        if (!fighter.IsAnimationOver)
        {
            HoldTeleport(fighter, fighter.AnimatedSprite.CurrentFrameIndex >= VANISHED_FROM_FRAME);
            return;
        }
        
        // Já invisível: muda de lugar e reaparece de frente para o oponente
        fighter.Shift(_teleportDirection * TELEPORT_DISTANCE);
        
        float toOpponent = fighter.Opponent.Position.X - fighter.Position.X;
        if (toOpponent != 0f) fighter.FacingRight = toOpponent > 0f;
        
        fighter.ChangeMove(fighter.CurrentMove == Vanish ? Appear : AirAppear);
        HoldTeleport(fighter, true);
    }
    
    /// <summary>
    /// Durante todo o teleporte ele fica parado, mesmo no ar.
    /// </summary>
    private static void HoldTeleport(Fighter fighter, bool isIntangible)
    {
        fighter.Velocity = Vector2.Zero;
        fighter.IsIntangible = isIntangible;
    }
    
    protected override void UpdateRunAnimation(Fighter fighter, float speed)
    {
        bool isStopping = fighter.AnimatedSprite.Animation?.Name == "stop";
        
        if (IsCoasting && (isStopping || speed >= STOP_ANIMATION_FROM))
            fighter.SetAnimation("stop");
        else
            base.UpdateRunAnimation(fighter, speed);
    }
}