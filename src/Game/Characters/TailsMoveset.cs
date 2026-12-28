using Microsoft.Xna.Framework;
using SonicBattleGame.Combat;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.Characters;

/// <summary>
/// Tails: corre menos que o Sonic, mas é leve: freia mais curto e as caudas dão mais controle no ar.
/// Golpes: combo de três no chão, giro na corrida, luva de mola para cima, corrente, dois golpes aéreos
/// e o voo, que não machuca, mas alcança onde ninguém pula.
/// </summary>
public class TailsMoveset : RunnerMoveset
{
    // Combo da tecla P: IQ200 -> IQ300 -> IQ400. O último e o Magic Upper atordoam por menos tempo do
    // que levam para terminar, para não prender quem está no canto (ver SonicMoveset)
    private static readonly Move Iq400 = new Move("IQ400 Attack", "attack_iq400", 8)
        { Hitstun = 0.36f, Knockback = 260f, Lift = 280f };
    private static readonly Move Iq300 = new Move("IQ300 Attack", "attack_iq300", 5, Iq400, 5)
        { Hitstun = 0.42f, Knockback = 30f };
    private static readonly Move Iq200 = new Move("IQ200 Attack", "attack_iq200", 4, Iq300, 4)
        { Hitstun = 0.35f, Knockback = 30f };
    
    private static readonly Move MagicHook = new Move("Magic Hook", "attack_hook", 16)
        { Hitstun = 0.55f, Knockback = 430f, Lift = 180f };
    private static readonly Move Cyclone = new Move("Tails Cyclone", "attack_cyclone", 8)
        { Hitstun = 0.4f, Knockback = 280f, Lift = 120f };
    private static readonly Move MagicUpper = new Move("Magic Upper", "attack_upper", 10)
        { Hitstun = 0.4f, Knockback = 70f, Lift = 440f };
    private static readonly Move Typhoon = new Move("Typhoon", "attack_typhoon", 7)
        { Hitstun = 0.35f, Knockback = 200f, Lift = 100f };
    private static readonly Move Dunk = new Move("Tails Dunk", "attack_dunk", 10)
        { Hitstun = 0.4f, Knockback = 160f };
    
    private const float CYCLONE_MIN_SPEED = 230f; // Mesmo saindo da caminhada, o giro avança
    private const float CYCLONE_BRAKE = 500f;
    private float _cycloneSpeed;
    
    // Voo: tecla de pulo + O, uma vez por pulo. Segurar o pulo sobe; soltar desce devagar; agachar pousa
    private const float FLY_TIME = 3f;         // Segundos até se cansar (no Sonic Advance, 8)
    // Altura máxima, em px acima do chão. Um pulo chega a 120; perto de 150, quase só o Sonic ainda o alcança
    private const float FLY_HEIGHT = 135f;
    private const float FLY_RISE = 190f;       // Velocidades em px/s; acelerações em px/s²
    private const float FLY_SINK = 40f;
    private const float FLY_LIFT_CHANGE = 1200f;
    private const float FLY_TAKEOFF = 320f;
    private const float FLY_SPEED = 260f;
    private const float FLY_ACCELERATION = 900f;
    private const float FLY_LANDING = 250f;    // Descida ao pousar de propósito
    private const float TIRED_FALL = 300f;     // Cansado, ainda bate as caudas: cai mais devagar que o normal
    
    // Quem aperta O um instante antes do pulo também voa, em vez de atacar
    private const float FLY_KEY_TOLERANCE = 0.1f;
    
    // O durante o voo o interrompe com o Tails Dunk
    private static readonly Move Fly = new Move("Tails Fly", "fly", 0, Dunk, 0) { IsControlled = true };
    private static readonly Move Tired = new Move("Tired", "fly_tired", 0) { IsControlled = true };
    
    private bool _hasFlown;
    private float _flyTime;
    private float _flyVelocity; // Vertical. Guardada aqui porque o Fighter soma a gravidade à dele
    private float _timeSinceO;
    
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
    
    public override Move SelectAttackP(Fighter fighter)
    {
        if (!fighter.IsGrounded) return Typhoon;
        if (fighter.State == FighterState.Crouch) return MagicUpper;
        
        // Derrapando ele já está se virando: golpeia parado, para o novo lado
        if (fighter.State != FighterState.Run || IsSkidding) return Iq200;
        
        _cycloneSpeed = Math.Max(CYCLONE_MIN_SPEED, Math.Abs(fighter.Velocity.X));
        return Cyclone;
    }
    
    public override Move SelectAttackO(Fighter fighter)
    {
        _timeSinceO = 0f;
        
        if (fighter.IsJumpHeld && !_hasFlown)
        {
            StartFlight(fighter);
            return Fly;
        }
        
        return fighter.IsGrounded ? MagicHook : Dunk;
    }
    
    public override float GetMoveVelocity(Fighter fighter, int direction, float deltaTime)
    {
        if (fighter.CurrentMove == Fly)
            return Approach(fighter.Velocity.X, direction * FLY_SPEED, FLY_ACCELERATION * deltaTime);
        
        // Cansado, não escolhe mais para onde ir
        if (fighter.CurrentMove == Tired)
            return Approach(fighter.Velocity.X, 0f, FLY_ACCELERATION * deltaTime);
        
        return base.GetMoveVelocity(fighter, direction, deltaTime);
    }
    
    public override void Update(Fighter fighter, float deltaTime)
    {
        _timeSinceO += deltaTime;
        
        if ((fighter.CurrentMove == MagicHook || fighter.CurrentMove == Dunk) && _timeSinceO <= FLY_KEY_TOLERANCE
            && fighter.IsJumpHeld && !_hasFlown)
        {
            StartFlight(fighter);
            fighter.ChangeMove(Fly);
        }
        
        if (fighter.CurrentMove == Fly)
            UpdateFlight(fighter, deltaTime);
        else if (fighter.CurrentMove == Tired)
            fighter.Velocity = new Vector2(fighter.Velocity.X, Math.Min(fighter.Velocity.Y, TIRED_FALL));
        else if (fighter.IsGrounded)
            _hasFlown = false;
        
        if (fighter.CurrentMove == Cyclone)
        {
            _cycloneSpeed = Math.Max(0f, _cycloneSpeed - CYCLONE_BRAKE * deltaTime);
            fighter.Velocity = new Vector2(fighter.FacingRight ? _cycloneSpeed : -_cycloneSpeed, fighter.Velocity.Y);
        }
        
        base.Update(fighter, deltaTime);
        
        // Trechos que se repetem depois de uma abertura
        if (fighter.IsAnimationOver)
        {
            string current = fighter.AnimatedSprite.Animation?.Name;
            if (fighter.State == FighterState.Crouch && current == "crouch")
                fighter.SetAnimation("crouch_loop");
            else if (fighter.State == FighterState.Victory && current == "victory")
                fighter.SetAnimation("victory_loop");
        }
    }
    
    private void StartFlight(Fighter fighter)
    {
        _hasFlown = true;
        _flyTime = 0f;
        
        // Do chão, o impulso o tira do solo; no ar, aproveita o do pulo
        _flyVelocity = fighter.IsGrounded ? -FLY_TAKEOFF : fighter.Velocity.Y;
    }
    
    private void UpdateFlight(Fighter fighter, float deltaTime)
    {
        _flyTime += deltaTime;
        
        if (fighter.IsCrouchHeld || fighter.IsInputReleased)
        {
            fighter.Velocity = new Vector2(fighter.Velocity.X, FLY_LANDING);
            fighter.EndMove();
            return;
        }
        
        if (_flyTime >= FLY_TIME)
        {
            fighter.Velocity = new Vector2(fighter.Velocity.X, 0f);
            fighter.ChangeMove(Tired);
            return;
        }
        
        _flyVelocity = Approach(_flyVelocity, fighter.IsJumpHeld ? -FLY_RISE : FLY_SINK, FLY_LIFT_CHANGE * deltaTime);
        
        // Perto do limite, sobe cada vez menos, em vez de bater em um teto
        float room = FLY_HEIGHT - (Constants.GROUND_Y - fighter.Position.Y);
        _flyVelocity = Math.Max(_flyVelocity, -room * 8f);
        
        fighter.Velocity = new Vector2(fighter.Velocity.X, _flyVelocity);
    }
}
