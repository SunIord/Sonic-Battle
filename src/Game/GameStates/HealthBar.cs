using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace SonicBattleGame.GameStates;

/// <summary>
/// Barra de vida de um jogador. Só desenha: a vida pertence ao Fighter.
/// </summary>
public class HealthBar
{
    private const int BORDER = 4;
    private static readonly Color FillColor = new Color(255, 215, 0);
    private static readonly Color EmptyColor = new Color(40, 40, 40);
    
    private readonly Rectangle _bounds;
    private readonly Color _playerColor;
    private readonly string _label;
    private readonly bool _isLeftSide;
    
    public HealthBar(Rectangle bounds, Color playerColor, string label, bool isLeftSide)
    {
        _bounds = bounds;
        _playerColor = playerColor;
        _label = label;
        _isLeftSide = isLeftSide;
    }
    
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font, int health, int maxHealth)
    {
        Rectangle inside = _bounds;
        inside.Inflate(-BORDER, -BORDER);
        
        // Arredonda para cima: qualquer vida acima de zero continua visível
        int fillWidth = Math.Clamp((int)MathF.Ceiling(inside.Width * (float)health / maxHealth), 0, inside.Width);
        
        // As duas barras esvaziam em direção ao centro da tela
        int fillX = _isLeftSide ? inside.Right - fillWidth : inside.X;
        
        spriteBatch.Draw(pixel, _bounds, _playerColor);
        spriteBatch.Draw(pixel, inside, EmptyColor);
        spriteBatch.Draw(pixel, new Rectangle(fillX, inside.Y, fillWidth, inside.Height), FillColor);
        
        if (font == null) return;
        
        float labelX = _isLeftSide ? _bounds.X : _bounds.Right - font.MeasureString(_label).X;
        Vector2 labelPosition = new Vector2(MathF.Round(labelX), _bounds.Bottom + 4);
        spriteBatch.DrawString(font, _label, labelPosition + Vector2.One, Color.Black);
        spriteBatch.DrawString(font, _label, labelPosition, Color.White);
    }
}
