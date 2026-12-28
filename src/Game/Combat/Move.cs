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
    
    /// <summary>
    /// Golpe seguinte se a mesma tecla for pressionada durante este (null = fim do combo).
    /// </summary>
    public Move Next { get; }
    
    /// <summary>
    /// Índice do frame a partir do qual Next pode interromper este golpe,
    /// pulando o resto da recuperação.
    /// </summary>
    public int ChainFrame { get; }
    
    public Move(string name, string animation, int damage, Move next = null, int chainFrame = int.MaxValue)
    {
        Name = name;
        Animation = animation;
        Damage = damage;
        Next = next;
        ChainFrame = chainFrame;
    }
}
