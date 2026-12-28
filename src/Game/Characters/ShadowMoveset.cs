using SonicBattleGame.Combat;

namespace SonicBattleGame.Characters;

/// <summary>
/// Shadow: patina com os jatos dos sapatos. Quase tão rápido quanto o Sonic, embala mais cedo,
/// mas desliza mais para parar, com os jatos virados para a frente.
/// Golpes ainda são os básicos do Moveset.
/// </summary>
public class ShadowMoveset : RunnerMoveset
{
    private const float STOP_ANIMATION_FROM = 200f; // Mais devagar que isso, para sem usar os jatos
    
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
    
    protected override void UpdateRunAnimation(Fighter fighter, float speed)
    {
        bool isStopping = fighter.AnimatedSprite.Animation?.Name == "stop";
        
        if (IsCoasting && (isStopping || speed >= STOP_ANIMATION_FROM))
            fighter.SetAnimation("stop");
        else
            base.UpdateRunAnimation(fighter, speed);
    }
}