namespace SonicBattleGame.Combat;

/// <summary>
/// Um golpe: seu nome, qual animação tocar, quanto dano causa e como ele se encadeia no próximo do combo.
/// É só a definição, compartilhada por todas as execuções; o estado de cada uma fica em AttackExecution.
/// Frames, tempos, pivôs e hitboxes ficam no JSON do personagem; movimentação especial fica no Moveset.
/// </summary>
public class Move
{
    public string Name { get; }
    
    public string Animation { get; }
    
    public int Damage { get; }
    
    /// <summary>
    /// Quantas vezes uma mesma execução pode causar dano ao mesmo alvo. Cada acerto
    /// precisa de um novo contato: permanecer encostado não conta de novo.
    /// </summary>
    public int MaxHitsPerTarget { get; init; } = 1;
    
    // Reação de quem é atingido
    
    /// <summary>Segundos que o alvo fica sem controle.</summary>
    public float Hitstun { get; init; } = 0.3f;
    
    /// <summary>
    /// Velocidade inicial (px/s) com que o alvo é empurrado para longe do atacante. Diminui até zero
    /// durante o hitstun, então a distância é cerca de Knockback * Hitstun / 2.
    /// </summary>
    public float Knockback { get; init; }
    
    /// <summary>Velocidade inicial (px/s) para cima. 0 = o alvo não sai do chão.</summary>
    public float Lift { get; init; }
    
    /// <summary>
    /// Golpe seguinte se a mesma tecla for pressionada durante este (null = fim do combo).
    /// </summary>
    public Move Next { get; }
    
    /// <summary>
    /// Índice do frame a partir do qual Next pode interromper este golpe,
    /// pulando o resto da recuperação.
    /// </summary>
    public int ChainFrame { get; }
    
    /// <summary>
    /// O golpe não termina com a animação: dura até o Moveset chamar Fighter.EndMove ou Fighter.ChangeMove.
    /// Enquanto isso, o jogador escolhe a direção, e Moveset.GetMoveVelocity decide como ele se move.
    /// </summary>
    public bool IsControlled { get; init; }
    
    public Move(string name, string animation, int damage, Move next = null, int chainFrame = int.MaxValue)
    {
        Name = name;
        Animation = animation;
        Damage = damage;
        Next = next;
        ChainFrame = chainFrame;
    }
}
