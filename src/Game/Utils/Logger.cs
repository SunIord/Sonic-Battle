using System;

namespace SonicBattleGame.Utils;

/// <summary>
/// Único ponto de saída de texto no terminal. Não altera nada do jogo, só informa.
/// Categoria nova: um campo, uma propriedade e um método, como as que já existem.
/// </summary>
public static class Logger
{
    // Configuração
    
    /// <summary>Desliga tudo quando false, inclusive avisos e erros, qualquer que seja a categoria.</summary>
    public static bool Enabled { get; set; } = true;
    
    private static bool _combat = false;
    private static bool _collision = false;
    private static bool _game = false;
    
    // Já consideram Enabled. Em código que roda durante a luta, conferir antes de montar o texto:
    //     if (Logger.CombatEnabled) Logger.Combat($"...");
    public static bool CombatEnabled { get => Enabled && _combat; set => _combat = value; }
    public static bool CollisionEnabled { get => Enabled && _collision; set => _collision = value; }
    public static bool GameEnabled { get => Enabled && _game; set => _game = value; }
    
    /// <summary>Golpes aceitos e seus efeitos.</summary>
    public static void Combat(string message) => Write(CombatEnabled, "COMBAT", message);
    
    /// <summary>Contatos entre hitbox e hurtbox. Não tem relação com os círculos desenhados na tela.</summary>
    public static void Collision(string message) => Write(CollisionEnabled, "COLLISION", message);
    
    /// <summary>Carregamento e andamento geral do jogo.</summary>
    public static void Game(string message) => Write(GameEnabled, "GAME", message);
    
    /// <summary>Algo está faltando ou inválido, mas o jogo continua com uma alternativa.</summary>
    public static void Warning(string message) => Write(Enabled, "WARNING", message);
    
    /// <summary>Uma operação falhou.</summary>
    public static void Error(string message) => Write(Enabled, "ERROR", message);
    
    private static void Write(bool enabled, string tag, string message)
    {
        if (enabled) Console.WriteLine($"[{tag}] {message}");
    }
}
