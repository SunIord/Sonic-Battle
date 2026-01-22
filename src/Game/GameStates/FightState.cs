using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SonicBattleGame.GameStates;

public class FightState : IGameState
{
    private GraphicsDevice _graphicsDevice;
    
    public FightState(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }
    
    public void Update(GameTime gameTime)
    {
        // Lógica da luta virá aqui
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Tela preta - não desenha nada por enquanto
    }
}