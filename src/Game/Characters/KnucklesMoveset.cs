using Microsoft.Xna.Framework;
using SonicBattleGame.Combat;
using System;

namespace SonicBattleGame.Characters;

/// <summary>
/// Golpes do Knuckles: socos no chão, combo de três golpes e investida aérea.
/// </summary>
public class KnucklesMoveset : Moveset
{
    private const float GRINDER_SPEED = 420f;
    
    // Desaceleração (px/s²) de quem ataca vindo da corrida
    private const float DOUBLE_PUNCH_BRAKE = 900f;
    private const float MEGATON_BRAKE = 2000f;
    private const int DOUBLE_PUNCH_HIT_FRAME = 4; // Antes disso ele ainda está saltando para o soco
    
    // Combo da tecla P: Straight -> Chop -> Upper
    // Straight e Chop seguram e empurram pouco para o golpe seguinte alcançar; o Upper encerra e afasta
    private static readonly Move Upper = new Move("Upper Attack", "attack_upper", 9)
        { Hitstun = 0.5f, Knockback = 240f, Lift = 320f };
    private static readonly Move Chop = new Move("Chop Attack", "attack_chop", 6, Upper, 5)
        { Hitstun = 0.45f, Knockback = 35f };
    private static readonly Move Straight = new Move("Straight Attack", "attack_straight", 5, Chop, 5)
        { Hitstun = 0.38f, Knockback = 30f };
    
    private static readonly Move MegatonHook = new Move("Megaton Hook", "attack_heavy", 18)
        { Hitstun = 0.6f, Knockback = 500f };
    private static readonly Move DoublePunch = new Move("Double Punch", "attack_dash", 10)
        { Hitstun = 0.4f, Knockback = 350f };
    private static readonly Move Enrage = new Move("Enrage", "attack_enrage", 12)
        { Hitstun = 0.5f, Knockback = 280f, Lift = 250f };
    private static readonly Move AirHook = new Move("Air Hook", "attack_air", 8)
        { Hitstun = 0.35f, Knockback = 200f, Lift = 150f };
    private static readonly Move GrinderAttack = new Move("Grinder Attack", "attack_grinder", 8)
        { Hitstun = 0.45f, Knockback = 520f };
    
    private bool _grinderUsed;
    private float _momentum; // Velocidade trazida da corrida para o golpe atual
    
    public override Move SelectAttackP(Fighter fighter)
    {
        if (!fighter.IsGrounded) return AirHook;
        
        _momentum = GetRunMomentum(fighter);
        return fighter.State == FighterState.Run ? DoublePunch : Straight;
    }
    
    public override Move SelectAttackO(Fighter fighter)
    {
        if (fighter.IsGrounded)
        {
            // O Enrage começa com ele encolhido e plantado: sai da postura agachada
            _momentum = GetRunMomentum(fighter);
            return fighter.State == FighterState.Crouch ? Enrage : MegatonHook;
        }
        
        // Uma investida por pulo; sem o limite ele voaria indefinidamente
        if (_grinderUsed) return AirHook;
        
        _grinderUsed = true;
        return GrinderAttack;
    }
    
    public override void Update(Fighter fighter, float deltaTime)
    {
        if (fighter.IsGrounded)
            _grinderUsed = false;
        
        float direction = fighter.FacingRight ? 1f : -1f;
        
        if (fighter.CurrentMove == DoublePunch)
        {
            // Salta com o embalo da corrida e freia com os pés no chão durante o soco
            if (fighter.AnimatedSprite.CurrentFrameIndex >= DOUBLE_PUNCH_HIT_FRAME)
                _momentum = Math.Max(0f, _momentum - DOUBLE_PUNCH_BRAKE * deltaTime);
            
            fighter.Velocity = new Vector2(direction * _momentum, fighter.Velocity.Y);
        }
        else if (fighter.CurrentMove == MegatonHook)
        {
            // Golpe plantado: da corrida sobra só uma derrapada curta
            _momentum = Math.Max(0f, _momentum - MEGATON_BRAKE * deltaTime);
            fighter.Velocity = new Vector2(direction * _momentum, fighter.Velocity.Y);
        }
        else if (fighter.CurrentMove == GrinderAttack)
        {
            // Investida reta: a gravidade só volta quando o golpe termina
            fighter.Velocity = new Vector2(direction * GRINDER_SPEED, 0f);
        }
    }
    
    private static float GetRunMomentum(Fighter fighter)
    {
        return fighter.State == FighterState.Run ? Math.Abs(fighter.Velocity.X) : 0f;
    }
}
