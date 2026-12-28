using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SonicBattleGame.GameStates;

public class GameStateManager
{
    private IGameState _currentState;
    
    public IGameState CurrentState => _currentState;
    
    /// <summary>
    /// Troca o estado atual e libera o anterior. O manager é o dono dos estados:
    /// eles não devem chamar Dispose em si mesmos. Passe null para encerrar.
    /// </summary>
    public void ChangeState(IGameState newState)
    {
        if (ReferenceEquals(_currentState, newState)) return;
        
        IGameState previousState = _currentState;
        _currentState = newState;
        previousState?.Dispose();
    }
    
    public void Update(GameTime gameTime)
    {
        _currentState?.Update(gameTime);
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        _currentState?.Draw(spriteBatch);
    }
}