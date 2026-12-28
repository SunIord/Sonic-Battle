namespace SonicBattleGame.Combat;

/// <summary>
/// O que diferencia um personagem dos outros: como ele anda, quais golpes ele tem e como eles o movem.
/// Esta classe base serve a personagens simples; os demais sobrescrevem o que precisarem.
/// Cada Fighter tem sua própria instância, então ela pode guardar estado da luta.
/// </summary>
public class Moveset
{
    private const float MOVE_SPEED = 300f;
    
    private static readonly Move Light = new Move("Light Attack", "attack_light", 5) { Hitstun = 0.3f, Knockback = 60f };
    private static readonly Move Heavy = new Move("Heavy Attack", "attack_heavy", 12) { Hitstun = 0.5f, Knockback = 300f };
    private static readonly Move Air = new Move("Air Attack", "attack_air", 8) { Hitstun = 0.35f, Knockback = 200f };
    
    /// <summary>
    /// Velocidade horizontal ao andar, controlar o pulo ou um golpe com Move.IsControlled, a partir da atual (fighter.Velocity.X).
    /// Direction: -1 = esquerda, 1 = direita, 0 = nenhuma tecla. Aqui, parte e para na hora.
    /// </summary>
    public virtual float GetMoveVelocity(Fighter fighter, int direction, float deltaTime)
    {
        return direction * MOVE_SPEED;
    }
    
    /// <summary>
    /// Escolhe o golpe da tecla P. Chamado antes da troca de estado, então
    /// fighter.State ainda indica o que ele estava fazendo. Null = nenhum golpe.
    /// </summary>
    public virtual Move SelectAttackP(Fighter fighter)
    {
        return fighter.IsGrounded ? Light : Air;
    }
    
    /// <summary>
    /// Escolhe o golpe da tecla O. Mesmas regras de SelectAttackP.
    /// </summary>
    public virtual Move SelectAttackO(Fighter fighter)
    {
        return fighter.IsGrounded ? Heavy : Air;
    }
    
    /// <summary>
    /// Chamado a cada frame, depois da gravidade e antes de mover o fighter:
    /// o Velocity definido aqui é o que vale neste frame.
    /// </summary>
    public virtual void Update(Fighter fighter, float deltaTime)
    {
    }
}
