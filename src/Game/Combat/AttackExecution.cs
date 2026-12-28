using System.Collections.Generic;

namespace SonicBattleGame.Combat;

/// <summary>
/// Uma execução de um golpe. O Move é compartilhado por todas as execuções; o que pertence
/// a esta fica aqui. Cada ataque iniciado cria a sua, então a própria instância é a identidade.
/// </summary>
public class AttackExecution
{
    public Fighter Attacker { get; }
    public Move Move { get; }
    
    private readonly Dictionary<Fighter, int> _hits = new();
    
    public AttackExecution(Fighter attacker, Move move)
    {
        Attacker = attacker;
        Move = move;
    }
    
    /// <summary>
    /// Quantas vezes esta execução já acertou o alvo.
    /// </summary>
    public int GetHits(Fighter target)
    {
        return _hits.GetValueOrDefault(target);
    }
    
    /// <summary>
    /// Decide se um contato vale como acerto e, se valer, o registra.
    /// False = o golpe já acertou este alvo o máximo de vezes permitido.
    /// </summary>
    public bool TryRegisterHit(Fighter target)
    {
        int hits = GetHits(target);
        if (hits >= Move.MaxHitsPerTarget) return false;
        
        _hits[target] = hits + 1;
        return true;
    }
}
