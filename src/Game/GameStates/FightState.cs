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
        
        // Configura controles
        _player1Controller = new FighterController(_player1, 
            Keys.A, Keys.D, Keys.W, Keys.S, Keys.Q, Keys.P, Keys.O);
        
        _player2Controller = new FighterController(_player2,
            Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.OemQuestion, Keys.N, Keys.M);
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
        _player1Hits.Update();
        _player2Hits.Update();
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
        }
        
        _disposed = true;
    }
    
    ~FightState()
    {
        Dispose(false);
    }
}