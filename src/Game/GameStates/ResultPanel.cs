using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.GameStates;

/// <summary>
/// Quadro com o resultado do round. Só desenha: fica acima dos fighters, sem cobri-los.
/// </summary>
public class ResultPanel
{
    private const int BORDER = 4;
    private static readonly Color BackColor = new Color(40, 40, 40);
    
    private readonly Rectangle _bounds;
    private readonly Color _color;
    private readonly string _title;
    private readonly string _subtitle;
    
    public ResultPanel(Rectangle bounds, Color color, string title, string subtitle)
    {
        _bounds = bounds;
        _color = color;
        _title = title;
        _subtitle = subtitle;
    }
    
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        Rectangle inside = _bounds;
        inside.Inflate(-BORDER, -BORDER);
        
        spriteBatch.Draw(pixel, _bounds, _color);
        spriteBatch.Draw(pixel, inside, BackColor);
        
        if (font == null) return;
        
        DrawCentered(spriteBatch, font, _title, inside.Y + 16, 3f, Color.White);
        DrawCentered(spriteBatch, font, _subtitle, inside.Y + 78, 1.5f, Color.White);
        DrawCentered(spriteBatch, font, Constants.RESULT_OPTIONS_TEXT, inside.Y + 122, 1f, Color.GhostWhite);
    }
    
    private void DrawCentered(SpriteBatch spriteBatch, SpriteFont font, string text, int y, float scale, Color color)
    {
        float x = _bounds.Center.X - font.MeasureString(text).X * scale / 2f;
        spriteBatch.DrawString(font, text, new Vector2(MathF.Round(x), y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}
