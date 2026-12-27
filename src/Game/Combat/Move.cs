namespace SonicBattleGame.Combat;

/// <summary>
/// Um golpe: qual animação tocar e como ele se encadeia no próximo do combo.
/// Frames, tempos e pivôs ficam no JSON do personagem; movimentação especial fica no Moveset.
/// </summary>
public class Move
{
    public string Animation { get; }
    
    /// <summary>
    /// Golpe seguinte se a mesma tecla for pressionada durante este (null = fim do combo).
    /// </summary>
    public Move Next { get; }
    
    /// <summary>
    /// Índice do frame a partir do qual Next pode interromper este golpe,
    /// pulando o resto da recuperação.
    /// </summary>
    public int ChainFrame { get; }
    
    public Move(string animation, Move next = null, int chainFrame = int.MaxValue)
    {
        Animation = animation;
        Next = next;
        ChainFrame = chainFrame;
    }
}
