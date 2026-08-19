namespace SonicBattleGame.Utils;

public static class Constants
{
    // Configurações de janela
    public const int WINDOW_WIDTH = 1280;
    public const int WINDOW_HEIGHT = 720;
    public const string GAME_TITLE = "Sonic Battle 1.0.0";
    
    // Paths - Atlas
    public const string ATLAS_BASE_PATH = "../../assets/atlases";
    public const string ICONS_ATLAS_PATH = "../../assets/atlases/icons-atlas";
    public const string PREVIEWS_ATLAS_PATH = "../../assets/atlases/previews-atlas";
    public const string BACKGROUNDS_ATLAS_PATH = "../../assets/atlases/backgrounds-atlas";
    
    // Content Pipeline
    public const string MENU_FONT_NAME = "MenuFont";
    
    // Textos
    public const string PRESS_START_TEXT = "PRESS SPACE TO START";
    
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
    public const float GROUND_Y = 600f;
}