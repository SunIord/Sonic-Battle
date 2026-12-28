using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.Combat;
using SonicBattleGame.Characters;
using SonicBattleGame.Graphics;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.GameStates;

public class FightState : IGameState, IDisposable
{
    private GraphicsDevice _graphicsDevice;
    private BackgroundRenderer _backgroundRenderer;
    
    private Fighter _player1;
    private Fighter _player2;
    private FighterController _player1Controller;
    private FighterController _player2Controller;
    
    // Um detector por atacante
    private HitDetector _player1Hits;
    private HitDetector _player2Hits;
    private CollisionDebugRenderer _collisionDebug;
    
    private Texture2D _pixel;
    private SpriteFont _font;
    private HealthBar _player1HealthBar;
    private HealthBar _player2HealthBar;
    
    private CharacterData _p1Character;
    private CharacterData _p2Character;
    
    private bool _disposed = false;
    
    public FightState(GraphicsDevice graphicsDevice, CharacterData player1Character, CharacterData player2Character)
    {
        _graphicsDevice = graphicsDevice;
        
        _backgroundRenderer = new BackgroundRenderer(graphicsDevice, Constants.BG_FIGHT);
        
        _p1Character = player1Character;
        _p2Character = player2Character;
        
        // Cria fighters
        Vector2 p1StartPos = new Vector2(200, Constants.GROUND_Y);
        Vector2 p2StartPos = new Vector2(1000, Constants.GROUND_Y);
        
        _player1 = new Fighter(_p1Character, p1StartPos, true, graphicsDevice);
        _player2 = new Fighter(_p2Character, p2StartPos, false, graphicsDevice);
        
        // Aplica mudança de cor se mesmos personagens
        bool sameCharacter = _p1Character.Index == _p2Character.Index;
        _player2.ApplyColorShift(sameCharacter);
        
        // Colisão: no mesmo personagem, o nome sozinho não diria quem acertou quem
        string p1Label = sameCharacter ? $"{_p1Character.Name} (P1)" : _p1Character.Name;
        string p2Label = sameCharacter ? $"{_p2Character.Name} (P2)" : _p2Character.Name;
        _player1Hits = new HitDetector(_player1, p1Label, _player2, p2Label);
        _player2Hits = new HitDetector(_player2, p2Label, _player1, p1Label);
        
        if (Constants.SHOW_COLLISION_DEBUG)
            _collisionDebug = new CollisionDebugRenderer(graphicsDevice);
        
        CreateHealthBars();
        
        // Configura controles
        _player1Controller = new FighterController(_player1, 
            Keys.A, Keys.D, Keys.W, Keys.S, Keys.Q, Keys.P, Keys.O);
        
        _player2Controller = new FighterController(_player2,
            Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.OemQuestion, Keys.N, Keys.M);
    }
    
    private void CreateHealthBars()
    {
        _pixel = new Texture2D(_graphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        
        try
        {
            _font = Main.Instance.Content.Load<SpriteFont>(Constants.MENU_FONT_NAME);
        }
        catch
        {
            _font = null;
        }
        
        const int margin = 40, top = 24, width = 480, height = 30;
        int screenWidth = _graphicsDevice.Viewport.Width;
        
        _player1HealthBar = new HealthBar(new Rectangle(margin, top, width, height),
            SelectionColors.Player1, $"P1  {_p1Character.Name}", true);
        _player2HealthBar = new HealthBar(new Rectangle(screenWidth - margin - width, top, width, height),
            SelectionColors.Player2, $"P2  {_p2Character.Name}", false);
    }
    
    public void Update(GameTime gameTime)
    {
        if (_disposed)
            return;
        
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        _player1Controller.Update();
        _player2Controller.Update();
        
        _player1.Update(deltaTime);
        _player2.Update(deltaTime);
        
        // Só depois dos dois se moverem, para comparar posições do mesmo instante
        bool player1Connected = _player1Hits.Update();
        bool player2Connected = _player2Hits.Update();
        
        // Só depois de detectar os dois lados: golpes simultâneos valem para ambos
        if (player1Connected) RegisterHit(_player1Hits);
        if (player2Connected) RegisterHit(_player2Hits);
    }
    
    /// <summary>
    /// Transforma um contato em dano e reação, se a regra do golpe ainda permitir.
    /// </summary>
    private static void RegisterHit(HitDetector detector)
    {
        AttackExecution attack = detector.Contact;
        Fighter target = detector.Defender;
        
        if (!attack.TryRegisterHit(target)) return;
        
        Move move = attack.Move;
        target.TakeDamage(move.Damage);
        
        // Empurra para longe de quem atacou; exatamente na mesma posição, para onde ele está virado
        int away = Math.Sign(target.Position.X - attack.Attacker.Position.X);
        if (away == 0) away = attack.Attacker.FacingRight ? 1 : -1;
        target.EnterHitstun(move.Hitstun, new Vector2(away * move.Knockback, -move.Lift));
        
        if (Logger.CombatEnabled)
        {
            Logger.Combat($"{detector.AttackerLabel} -> {detector.DefenderLabel} | {move.Name} | " +
                          $"{move.Damage} damage | {target.Health} HP remaining");
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_disposed)
            return;
        
        _backgroundRenderer.Draw(spriteBatch);
        
        _player1.Draw(spriteBatch);
        _player2.Draw(spriteBatch);
        
        if (_collisionDebug != null)
        {
            _collisionDebug.DrawHurtboxes(spriteBatch, _player1.GetHurtboxes());
            _collisionDebug.DrawHurtboxes(spriteBatch, _player2.GetHurtboxes());
            _collisionDebug.DrawHitboxes(spriteBatch, _player1.GetHitboxes());
            _collisionDebug.DrawHitboxes(spriteBatch, _player2.GetHitboxes());
        }
        
        _player1HealthBar.Draw(spriteBatch, _pixel, _font, _player1.Health, Fighter.MAX_HEALTH);
        _player2HealthBar.Draw(spriteBatch, _pixel, _font, _player2.Health, Fighter.MAX_HEALTH);
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;
        
        if (disposing)
        {
            _player1?.Dispose();
            _player2?.Dispose();
            _collisionDebug?.Dispose();
            _pixel?.Dispose();
        }
        
        _disposed = true;
    }
    
    ~FightState()
    {
        Dispose(false);
    }
}