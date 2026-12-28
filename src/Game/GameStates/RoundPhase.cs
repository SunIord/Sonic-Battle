namespace SonicBattleGame.GameStates;

/// <summary>
/// Etapas de um round, sempre nesta ordem.
/// </summary>
public enum RoundPhase
{
    /// <summary>Combate normal, até alguém ficar sem vida.</summary>
    Fighting,
    
    /// <summary>KO: sem controles nem dano, espera a queda e o fim do que o outro fazia.</summary>
    Finishing,
    
    /// <summary>O vencedor comemora. Pulada no empate.</summary>
    Victory,
    
    /// <summary>Resultado na tela: revanche ou menu.</summary>
    Result
}
