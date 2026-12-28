using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.Combat;
using SonicBattleGame.Characters;
using SonicBattleGame.Graphics;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.GameStates;

/// <summary>
/// Um round, do início ao resultado (ver RoundPhase). A revanche é um FightState novo:
/// nada do round anterior sobrevive, então não há o que reiniciar.
/// </summary>
public class FightState : IGameState, IDisposable
{
    private const float KO_PAUSE = 0.5f;       // Segundos entre todos pararem e a vitória
    private const float MIN_VICTORY_TIME = 1f; // Antes do resultado, mesmo sem animação de vitória
    private const float SEPARATION_SPEED = 600f; // px/s com que dois corpos sobrepostos se afastam
    
    private GraphicsDevice _graphicsDevice;
    private GameStateManager _stateManager;
    private BackgroundRenderer _backgroundRenderer;
    
    private Fighter _player1;
    private Fighter _player2;
    private int _player2Side = 1; // 1 = à direita do P1, -1 = à esquerda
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
    
    // Fim do round
    private RoundPhase _phase = RoundPhase.Fighting;
    private float _phaseTimer = 0f;
    private Fighter _winner; // Null até ser decidido, e no empate
    private ResultPanel _resultPanel;
    private bool _rematchWasPressed;
    private bool _menuWasPressed;
    
    private PauseMenu _pauseMenu;
    
    private bool _disposed = false;
    
    public FightState(GraphicsDevice graphicsDevice, GameStateManager stateManager, CharacterData player1Character, CharacterData player2Character)
    {
        _graphicsDevice = graphicsDevice;
        _stateManager = stateManager;
        
        _backgroundRenderer = new BackgroundRenderer(graphicsDevice, Constants.BG_FIGHT);
        
        _p1Character = player1Character;
        _p2Character = player2Character;
        
        // Cria fighters
        Vector2 p1StartPos = new Vector2(Constants.PLAYER1_START_X, Constants.GROUND_Y);
        Vector2 p2StartPos = new Vector2(Constants.PLAYER2_START_X, Constants.GROUND_Y);
        
        _player1 = new Fighter(_p1Character, p1StartPos, true, graphicsDevice);
        _player2 = new Fighter(_p2Character, p2StartPos, false, graphicsDevice);
        _player1.Opponent = _player2;
        _player2.Opponent = _player1;
        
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
        _pauseMenu = new PauseMenu(graphicsDevice.Viewport.Bounds);
        
        // Configura controles
        _player1Controller = new FighterController(_player1, 
            Keys.A, Keys.D, Keys.W, Keys.S, Keys.Q, Keys.P, Keys.O);
        
        _player2Controller = new FighterController(_player2,
            Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.OemQuestion, Keys.N, Keys.M);
        
        if (Logger.GameEnabled) Logger.Game($"Round iniciado: {p1Label} x {p2Label}");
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
        
        if (!UpdatePause())
        {
            if (_phase == RoundPhase.Fighting)
                UpdateFight(deltaTime);
            else
                UpdateEnding(deltaTime);
        }
        
        // Por último: pode trocar de estado e liberar este
        UpdateResultInput();
    }
    
    /// <summary>
    /// Devolve true se a luta não deve avançar neste frame. O resultado já tem as próprias opções, então não pausa.
    /// </summary>
    private bool UpdatePause()
    {
        bool wasOpen = _pauseMenu.IsOpen;
        PauseChoice choice = _pauseMenu.Update(_phase != RoundPhase.Result);
        
        if (choice == PauseChoice.Continue)
        {
            _player1Controller.IgnoreHeldKeys();
            _player2Controller.IgnoreHeldKeys();
        }
        else if (choice == PauseChoice.MainMenu)
        {
            ReturnToMenu();
        }
        
        return wasOpen || _pauseMenu.IsOpen;
    }
    
    private void ReturnToMenu()
    {
        Logger.Game("Volta ao menu");
        _stateManager.ChangeState(new MenuState(_graphicsDevice, _font, _stateManager));
    }
    
    private void UpdateFight(float deltaTime)
    {
        _player1Controller.Update(deltaTime);
        _player2Controller.Update(deltaTime);
        
        MoveFighters(deltaTime);
        
        // Só depois dos dois se moverem, para comparar posições do mesmo instante
        bool player1Connected = _player1Hits.Update();
        bool player2Connected = _player2Hits.Update();
        
        // Só depois de detectar os dois lados: golpes simultâneos valem para ambos
        if (player1Connected) RegisterHit(_player1Hits);
        if (player2Connected) RegisterHit(_player2Hits);
        
        if (_player1.IsKnockedOut || _player2.IsKnockedOut)
            BeginFinishing();
    }
    
    private void MoveFighters(float deltaTime)
    {
        // Exatamente na mesma posição, vale o último lado em que estavam
        float previousGap = _player2.Position.X - _player1.Position.X;
        if (previousGap != 0f) _player2Side = Math.Sign(previousGap);
        
        _player1.Update(deltaTime);
        _player2.Update(deltaTime);
        
        SeparateFighters(previousGap, deltaTime);
    }
    
    /// <summary>
    /// Impede que um atravesse o outro, só na horizontal: na altura de um pulo, passam livremente.
    /// Cada um cede metade; quem está na parede não tem para onde ir, e o outro cede o resto.
    /// </summary>
    private void SeparateFighters(float previousGap, float deltaTime)
    {
        if (_player1.IsIntangible || _player2.IsIntangible) return;
        
        float bodies = _player1.BodyRadius + _player2.BodyRadius;
        if (Math.Abs(_player2.Position.Y - _player1.Position.Y) >= bodies) return;
        
        float gap = _player2.Position.X - _player1.Position.X;
        float overlap = bodies - gap * _player2Side;
        if (overlap <= 0f) return;
        
        // O avanço deste frame é desfeito por inteiro; o que já havia (um caiu sobre o outro) sai aos poucos
        float approach = Math.Max(0f, (previousGap - gap) * _player2Side);
        float push = Math.Min(overlap, approach + SEPARATION_SPEED * deltaTime);
        
        Fighter left = _player2Side > 0 ? _player1 : _player2;
        Fighter right = _player2Side > 0 ? _player2 : _player1;
        
        push += left.Shift(-push / 2f);
        push -= right.Shift(push);
        left.Shift(-push);
    }
    
    private void BeginFinishing()
    {
        SetPhase(RoundPhase.Finishing);
        
        // O golpe em andamento termina, mas não emenda em outro
        _player1.CancelQueuedCombo();
        _player2.CancelQueuedCombo();
        
        if (_player1.IsKnockedOut) Logger.Game($"KO: {_player1Hits.AttackerLabel}");
        if (_player2.IsKnockedOut) Logger.Game($"KO: {_player2Hits.AttackerLabel}");
    }
    
    /// <summary>
    /// Do KO em diante: os fighters só terminam seus movimentos. Os detectores não rodam, então não há dano.
    /// </summary>
    private void UpdateEnding(float deltaTime)
    {
        _player1Controller.Release(deltaTime);
        _player2Controller.Release(deltaTime);
        
        MoveFighters(deltaTime);
        
        _phaseTimer += deltaTime;
        
        if (_phase == RoundPhase.Finishing)
        {
            if (!_player1.IsAtRest || !_player2.IsAtRest)
                _phaseTimer = 0f;
            else if (_phaseTimer >= KO_PAUSE)
                DecideWinner();
        }
        else if (_phase == RoundPhase.Victory)
        {
            if (_phaseTimer >= MIN_VICTORY_TIME && _winner.IsAnimationOver)
                SetPhase(RoundPhase.Result);
        }
    }
    
    private void DecideWinner()
    {
        Rectangle panelBounds = new Rectangle(_graphicsDevice.Viewport.Width / 2 - 300, 180, 600, 160);
        
        if (_player1.IsKnockedOut && _player2.IsKnockedOut)
        {
            Logger.Game("Empate");
            _resultPanel = new ResultPanel(panelBounds, Color.White, "DRAW!", "DOUBLE K.O.");
            SetPhase(RoundPhase.Result);
            return;
        }
        
        bool player1Won = _player2.IsKnockedOut;
        _winner = player1Won ? _player1 : _player2;
        
        Logger.Game($"Vencedor: {(player1Won ? _player1Hits : _player2Hits).AttackerLabel}");
        _resultPanel = new ResultPanel(panelBounds,
            player1Won ? SelectionColors.Player1 : SelectionColors.Player2,
            player1Won ? "PLAYER 1 WINS!" : "PLAYER 2 WINS!",
            _winner.CharacterData.Name);
        
        _winner.Celebrate();
        SetPhase(RoundPhase.Victory);
    }
    
    private void SetPhase(RoundPhase phase)
    {
        _phase = phase;
        _phaseTimer = 0f;
    }
    
    private void UpdateResultInput()
    {
        KeyboardState keyboard = Keyboard.GetState();
        bool rematch = keyboard.IsKeyDown(Keys.Space) || keyboard.IsKeyDown(Keys.Enter);
        bool menu = keyboard.IsKeyDown(Keys.Back);
        
        // Acompanha as teclas desde o começo: uma já segurada quando o resultado aparece não conta
        bool rematchPressed = rematch && !_rematchWasPressed;
        bool menuPressed = menu && !_menuWasPressed;
        _rematchWasPressed = rematch;
        _menuWasPressed = menu;
        
        if (_phase != RoundPhase.Result) return;
        
        if (rematchPressed)
        {
            Logger.Game("Revanche");
            _stateManager.ChangeState(new FightState(_graphicsDevice, _stateManager, _p1Character, _p2Character));
        }
        else if (menuPressed)
        {
            ReturnToMenu();
        }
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
        Vector2 knockback = new Vector2(away * move.Knockback, -move.Lift);
        
        if (target.Health > 0)
            target.EnterHitstun(move.Hitstun, knockback);
        else
            target.KnockOut(knockback);
        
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
        
        if (_phase == RoundPhase.Result)
            _resultPanel.Draw(spriteBatch, _pixel, _font);
        
        if (_pauseMenu.IsOpen)
            _pauseMenu.Draw(spriteBatch, _pixel, _font);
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