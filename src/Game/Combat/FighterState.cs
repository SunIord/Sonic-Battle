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
    /// Jump - Pulando (Prioridade 3)
    /// </summary>
    Jump = 3,
    
    /// <summary>
    /// Crouch/Teleport - Agachado ou teleporte (Prioridade 7, interrompe ataques)
    /// </summary>
    Crouch = 7,
    
    /// <summary>
    /// AttackP - Ataque P (Prioridade 4)
    /// </summary>
    AttackP = 4,
    
    /// <summary>
    /// AttackO - Ataque O (Prioridade 5)
    /// </summary>
    AttackO = 5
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