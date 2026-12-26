using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace SonicBattleGame.GameStates;

public interface IGameState : IDisposable
{
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}