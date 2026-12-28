using System;
using System.IO;

namespace SonicBattleGame.Utils;

public static class Constants
{
    // Configurações de janela
    public const int WINDOW_WIDTH = 1280;
    public const int WINDOW_HEIGHT = 720;
    public const string GAME_TITLE = "Sonic Battle 1.0.0";
    
    // Paths - relativos ao executável, nunca ao diretório de trabalho
    public static readonly string ASSETS_PATH = Path.Combine(AppContext.BaseDirectory, "assets");
    public static readonly string ATLASES_PATH = Path.Combine(ASSETS_PATH, "atlases");
    public static readonly string FIGHTERS_PATH = Path.Combine(ASSETS_PATH, "fighters");
    
    // Content Pipeline
    public const string MENU_FONT_NAME = "MenuFont";
    
    // Textos
    public const string PRESS_START_TEXT = "PRESS SPACE TO START";
    public const string RESULT_OPTIONS_TEXT = "SPACE / ENTER: REMATCH          BACKSPACE: MAIN MENU";
    public const string PAUSE_TITLE_TEXT = "PAUSED";
    public const string PAUSE_CONTINUE_TEXT = "CONTINUE";
    public const string PAUSE_MENU_TEXT = "MAIN MENU";
    public const string PAUSE_KEYS_TEXT = "UP / DOWN: SELECT          SPACE / ENTER: CONFIRM";
    
    // Timing
    public const float BLINK_INTERVAL = 0.5f;
    
    // Atlas Names
    public const string ATLAS_ICONS = "icons";
    public const string ATLAS_PREVIEWS = "previews";
    public const string ATLAS_BACKGROUNDS = "backgrounds";
    
    // Background Names
    public const string BG_MENU = "menu";
    public const string BG_SELECT = "select";
    public const string BG_FIGHT = "angelIsland";
    
    // Physics
    public const float GRAVITY = 1500f;
    /// <summary>Y do pivô do fighter quando está no chão (não é a linha dos pés).</summary>
    public const float GROUND_Y = 580f;
    
    // Arena: o cenário é fixo e ocupa a tela toda. A folga deixa visível o corpo nas poses mais largas que o idle
    private const float ARENA_MARGIN = 16f;
    public const float ARENA_LEFT = ARENA_MARGIN;
    public const float ARENA_RIGHT = WINDOW_WIDTH - ARENA_MARGIN;
    
    // Posições iniciais, à mesma distância de cada parede
    public const float PLAYER1_START_X = 240f;
    public const float PLAYER2_START_X = WINDOW_WIDTH - PLAYER1_START_X;
    
    // Debug
    /// <summary>Desenha hurtboxes (azul) e hitboxes (vermelho). A detecção funciona mesmo com false.</summary>
    public static readonly bool SHOW_COLLISION_DEBUG = false;
}