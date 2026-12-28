using SonicBattleGame.Utils;

namespace SonicBattleGame.Combat;

/// <summary>
/// Detecta quando os golpes de um fighter (hitboxes) alcançam o corpo do outro (hurtboxes).
/// Só detecta contatos e os registra no log: não altera nenhum dos dois nem decide dano.
/// Cobre um sentido; a luta usa um detector para cada atacante.
/// </summary>
public class HitDetector
{
    private readonly Fighter _attacker;
    
    public Fighter Defender { get; }
    public string AttackerLabel { get; }
    public string DefenderLabel { get; }
    
    /// <summary>
    /// Execução de ataque que está em contato agora, ou null. Enquanto não muda, o contato é o mesmo.
    /// </summary>
    public AttackExecution Contact { get; private set; }
    
    public HitDetector(Fighter attacker, string attackerLabel, Fighter defender, string defenderLabel)
    {
        _attacker = attacker;
        AttackerLabel = attackerLabel;
        Defender = defender;
        DefenderLabel = defenderLabel;
    }
    
    /// <summary>
    /// Chamar uma vez por frame, depois que os dois fighters foram atualizados.
    /// Retorna true quando um contato começa neste frame, inclusive se o mesmo ataque se afastou e voltou.
    /// </summary>
    public bool Update()
    {
        bool touching = Circle.AnyIntersects(_attacker.GetHitboxes(), Defender.GetHurtboxes());
        AttackExecution contact = touching ? _attacker.CurrentAttack : null;
        
        if (contact == Contact) return false;
        
        Contact = contact;
        if (contact == null) return false;
        
        if (Logger.CollisionEnabled)
            Logger.Collision($"{AttackerLabel} -> {DefenderLabel} | {contact.Move.Name} | contact");
        
        return true;
    }
}
