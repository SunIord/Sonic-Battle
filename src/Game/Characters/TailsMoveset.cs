using SonicBattleGame.Combat;

namespace SonicBattleGame.Characters;

/// <summary>
/// Tails: corre menos que o Sonic, mas é leve: freia mais curto e as caudas dão mais controle no ar.
/// Golpes ainda são os básicos do Moveset.
/// </summary>
public class TailsMoveset : RunnerMoveset
{
    public TailsMoveset()
    {
        MaxSpeed = 370f;
        StartAcceleration = 2200f;
        RunAcceleration = 700f;
        StartSpeed = 180f;
        AirSpeed = 230f;
        Friction = 1700f;
        Brake = 2800f;
        
        Skid = 950f;
        SkidFrom = 300f;
        SkidTurnBelow = 150f;
        
        RunAnimationFrom = 300f;
        WalkAnimationBelow = 265f;
        WalkAnimationSpeed = 95f;
        BoredAfter = 6f; // Como em Sonic Advance
    }
    
    public override void Update(Fighter fighter, float deltaTime)
    {
        base.Update(fighter, deltaTime);
        
        // Agachado, as caudas continuam balançando
        if (fighter.State == FighterState.Crouch && fighter.AnimatedSprite.Animation?.Name == "crouch" && fighter.IsAnimationOver)
            fighter.SetAnimation("crouch_loop");
    }
}