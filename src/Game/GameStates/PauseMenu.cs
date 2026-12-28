using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.Utils;
using System;

namespace SonicBattleGame.GameStates;

public enum PauseChoice
{
    None,
    Continue,
    MainMenu
}

/// <summary>
/// Menu de pausa: abre com Esc e vale para os dois jogadores. Só escolhe e desenha;
/// quem congela a luta e executa a escolha é o FightState.
/// </summary>
public class PauseMenu
{
    private const int BORDER = 4;
    private const int WIDTH = 600;
    private const int HEIGHT = 210;
    private static readonly Color BackColor = new Color(40, 40, 40);
    private static readonly Color SelectedColor = new Color(255, 215, 0);
    private static readonly Color DimColor = Color.Black * 0.5f;
    
    private readonly Rectangle _screen;
    private readonly Rectangle _bounds;
    
    // Só conta a tecla que acabou de ser pressionada, nunca uma que já vinha segurada
    private KeyboardState _previousKeyboard = Keyboard.GetState();
    private PauseChoice _selected = PauseChoice.Continue;
    
    public bool IsOpen { get; private set; }
    
    public PauseMenu(Rectangle screen)
    {
        _screen = screen;
        _bounds = new Rectangle(screen.Center.X - WIDTH / 2, screen.Center.Y - HEIGHT / 2, WIDTH, HEIGHT);
    }
    
    /// <summary>
    /// Deve rodar em todo frame, mesmo fechado, para acompanhar as teclas.
    /// Devolve a escolha no frame em que ela é feita; o menu já se fecha sozinho.
    /// </summary>
    public PauseChoice Update(bool canOpen)
    {
        KeyboardState keyboard = Keyboard.GetState();
        PauseChoice choice = PauseChoice.None;
        
        if (!IsOpen)
        {
            if (canOpen && IsPressed(keyboard, Keys.Escape))
            {
                IsOpen = true;
                _selected = PauseChoice.Continue;
            }
        }
        else if (IsPressed(keyboard, Keys.Escape))
        {
            choice = PauseChoice.Continue;
        }
        else if (IsPressed(keyboard, Keys.Space) || IsPressed(keyboard, Keys.Enter))
        {
            choice = _selected;
        }
        else if (IsPressed(keyboard, Keys.W) || IsPressed(keyboard, Keys.Up))
        {
            _selected = PauseChoice.Continue;
        }
        else if (IsPressed(keyboard, Keys.S) || IsPressed(keyboard, Keys.Down))
        {
            _selected = PauseChoice.MainMenu;
        }
        
        if (choice != PauseChoice.None) IsOpen = false;
        
        _previousKeyboard = keyboard;
        return choice;
    }
    
    private bool IsPressed(KeyboardState keyboard, Keys key)
    {
        return keyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);
    }
    
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, SpriteFont font)
    {
        Rectangle inside = _bounds;
        inside.Inflate(-BORDER, -BORDER);
        
        spriteBatch.Draw(pixel, _screen, DimColor);
        spriteBatch.Draw(pixel, _bounds, Color.White);
        spriteBatch.Draw(pixel, inside, BackColor);
        
        if (font == null) return;
        
        DrawCentered(spriteBatch, font, Constants.PAUSE_TITLE_TEXT, inside.Y + 14, 3f, Color.White);
        DrawOption(spriteBatch, font, Constants.PAUSE_CONTINUE_TEXT, PauseChoice.Continue, inside.Y + 80);
        DrawOption(spriteBatch, font, Constants.PAUSE_MENU_TEXT, PauseChoice.MainMenu, inside.Y + 118);
        DrawCentered(spriteBatch, font, Constants.PAUSE_KEYS_TEXT, inside.Y + 170, 1f, Color.GhostWhite);
    }
    
    private void DrawOption(SpriteBatch spriteBatch, SpriteFont font, string text, PauseChoice option, int y)
    {
        bool isSelected = _selected == option;
        DrawCentered(spriteBatch, font, isSelected ? $">  {text}  <" : text, y, 1.5f, isSelected ? SelectedColor : Color.Gray);
    }
    
    private void DrawCentered(SpriteBatch spriteBatch, SpriteFont font, string text, int y, float scale, Color color)
    {
        float x = _bounds.Center.X - font.MeasureString(text).X * scale / 2f;
        spriteBatch.DrawString(font, text, new Vector2(MathF.Round(x), y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}
