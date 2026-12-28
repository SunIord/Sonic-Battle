namespace SonicBattleGame.Combat;

/// <summary>
/// Estados do fighter baseado no sistema de prioridade (mutex).
/// Estados com prioridade maior sobrescrevem estados com prioridade menor.
/// </summary>
public enum FighterState
{
    /// <summary>
    /// Idle - Parado (Prioridade 0)
    /// </summary>
    Idle = 0,
    
    /// <summary>
    /// Pose - Provocação do jogador (Prioridade 1). Não é a comemoração do fim do round: essa é Victory.
    /// </summary>
    Pose = 1,
    
    /// <summary>
    /// Run - Correndo (Prioridade 2)
    /// </summary>
    Run = 2,
    
    /// <summary>
    /// Crouch - Tecla para baixo segurada (Prioridade 3). Postura comum a todos; o que
    /// ela permite depende do Moveset. Fica abaixo dos ataques: pode iniciá-los, não cancelá-los.
    /// </summary>
    Crouch = 3,
    
    /// <summary>
    /// Jump - Pulando (Prioridade 4)
    /// </summary>
    Jump = 4,
    
    /// <summary>
    /// AttackP - Ataque P (Prioridade 5)
    /// </summary>
    AttackP = 5,
    
    /// <summary>
    /// AttackO - Ataque O (Prioridade 6)
    /// </summary>
    AttackO = 6,
    
    /// <summary>
    /// Hurt - Atingido, sem controle até o hitstun acabar (Prioridade 7). Por estar acima de todas
    /// as ações do jogador, nenhuma o interrompe; só um novo acerto o reinicia.
    /// </summary>
    Hurt = 7,
    
    // Fim do round: nenhum destes termina sozinho, o próximo round cria fighters novos
    
    /// <summary>
    /// Victory - Comemoração do vencedor (Prioridade 8)
    /// </summary>
    Victory = 8,
    
    /// <summary>
    /// KO - Vida zerada: caindo com o último golpe (Prioridade 9)
    /// </summary>
    KO = 9,
    
    /// <summary>
    /// Defeated - No chão depois do KO, até o fim do round (Prioridade 10)
    /// </summary>
    Defeated = 10
}

/// <summary>
/// Extensões para FighterState.
/// </summary>
public static class FighterStateExtensions
{
    /// <summary>
    /// Retorna a prioridade do estado.
    /// </summary>
    public static int GetPriority(this FighterState state)
    {
        return (int)state;
    }
    
    /// <summary>
    /// Verifica se pode transitar para o novo estado baseado na prioridade.
    /// </summary>
    public static bool CanTransitionTo(this FighterState currentState, FighterState newState)
    {
        return newState.GetPriority() >= currentState.GetPriority();
    }
}