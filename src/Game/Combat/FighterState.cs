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
    /// Pose - Animação de vitória/taunt (Prioridade 1)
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
    /// Hurt - Atingido, sem controle até o hitstun acabar (Prioridade 7). Por ser o mais alto,
    /// nenhuma ação do jogador o interrompe; só um novo acerto o reinicia.
    /// </summary>
    Hurt = 7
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