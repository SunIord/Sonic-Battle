using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.Combat;

/// <summary>
/// Detecta quando os golpes de um fighter (hitboxes) alcançam o corpo do outro (hurtboxes).
/// Só detecta e registra no terminal: não altera nenhum dos dois.
/// Cobre um sentido; a luta usa um detector para cada atacante.
/// </summary>
public class HitDetector
{
    private readonly Fighter _attacker;
    private readonly Fighter _defender;
    private readonly string _attackerLabel;
    private readonly string _defenderLabel;
    
    /// <summary>
    /// Golpe que está em contato agora, ou null. Enquanto não muda, o contato é o mesmo.
    /// </summary>
    public Move ContactMove { get; private set; }
    
    public HitDetector(Fighter attacker, string attackerLabel, Fighter defender, string defenderLabel)
    {
        _attacker = attacker;
        _attackerLabel = attackerLabel;
        _defender = defender;
        _defenderLabel = defenderLabel;
    }
    
    /// <summary>
    /// Chamar uma vez por frame, depois que os dois fighters foram atualizados.
    /// </summary>
    public void Update()
    {
        bool touching = Circle.AnyIntersects(_attacker.GetHitboxes(), _defender.GetHurtboxes());
        Move move = touching ? _attacker.CurrentMove : null;
        
        if (move == ContactMove) return;
        
        ContactMove = move;
        
        if (move != null)
            Console.WriteLine($"[HITBOX] {_attackerLabel} -> {_defenderLabel} | {move.Name}");
    }
}
