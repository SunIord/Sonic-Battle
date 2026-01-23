using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System;
using System.Collections.Generic;

namespace SonicBattleGame.GameStates;

public class CharacterGrid
{
    private List<CharacterData> _characters;
    private int _boxSize = 100;
    private int _boxSpacing = 20;
    private int _columns = 4;
    
    private Rectangle _centerArea;
    private List<Rectangle> _gridPositions;
    private TextureAtlas _iconsAtlas;
    
    public List<Rectangle> GridPositions => _gridPositions;
    
    public CharacterGrid(List<CharacterData> characters, Rectangle centerArea, GraphicsDevice graphicsDevice)
    {
        _characters = characters;
        _centerArea = centerArea;
        
        _iconsAtlas = TextureAtlasManager.Instance.GetAtlas("icons");
        
        CalculateGridPositions();
    }
    
    private void CalculateGridPositions()
    {
        _gridPositions = new List<Rectangle>();
        
        int totalCharacters = _characters.Count;
        int rows = (int)Math.Ceiling((double)totalCharacters / _columns);
        
        int totalGridWidth = (_columns * _boxSize) + ((_columns - 1) * _boxSpacing);
        int totalGridHeight = (rows * _boxSize) + ((rows - 1) * _boxSpacing);
        
        int startX = _centerArea.X + (_centerArea.Width - totalGridWidth) / 2;
        int startY = _centerArea.Y + (_centerArea.Height - totalGridHeight) / 2;
        
        for (int i = 0; i < totalCharacters; i++)
        {
            int row = i / _columns;
            int col = i % _columns;
            
            int charsInThisRow = Math.Min(_columns, totalCharacters - (row * _columns));
            int rowWidth = (charsInThisRow * _boxSize) + ((charsInThisRow - 1) * _boxSpacing);
            int rowStartX = _centerArea.X + (_centerArea.Width - rowWidth) / 2;
            
            int x = rowStartX + (col * (_boxSize + _boxSpacing));
            int y = startY + (row * (_boxSize + _boxSpacing));
            
            _gridPositions.Add(new Rectangle(x, y, _boxSize, _boxSize));
        }
    }
    
    private string GetIconName(string characterName)
    {
        return $"{characterName.ToLower()}.png";
    }
    
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, int player1Index, int player2Index, bool player1Confirmed, bool player2Confirmed)
    {
        for (int i = 0; i < _characters.Count; i++)
        {
            Rectangle box = _gridPositions[i];
            CharacterData character = _characters[i];
            
            if (character.IsUnlocked && _iconsAtlas != null)
            {
                string iconName = GetIconName(character.Name);
                
                if (_iconsAtlas.HasRegion(iconName))
                {
                    Rectangle sourceRegion = _iconsAtlas.GetRegion(iconName);
                    spriteBatch.Draw(_iconsAtlas.Texture, box, sourceRegion, Color.White);
                }
                else
                {
                    // Fallback: quadrado colorido
                    spriteBatch.Draw(pixel, box, character.PreviewColor);
                }
            }
            else
            {
                Color fillColor = character.IsUnlocked ? character.PreviewColor : SelectionColors.Locked;
                spriteBatch.Draw(pixel, box, fillColor);
            }
            
            Color borderColor = GetBorderColor(i, player1Index, player2Index, character.IsUnlocked, player1Confirmed, player2Confirmed);
            int borderThickness = GetBorderThickness(i, player1Index, player2Index);
            
            DrawBorder(spriteBatch, pixel, box, borderColor, borderThickness);
        }
    }
    
    private Color GetBorderColor(int index, int player1Index, int player2Index, bool isUnlocked, bool player1Confirmed, bool player2Confirmed)
    {
        if (!isUnlocked)
            return Color.Transparent;
        
        bool p1Selected = player1Index == index;
        bool p2Selected = player2Index == index;
        
        if (p1Selected && p2Selected)
            return SelectionColors.BothPlayers;
        if (p1Selected)
            return SelectionColors.Player1;
        if (p2Selected)
            return SelectionColors.Player2;
        
        return Color.Black;
    }
    
    private int GetBorderThickness(int index, int player1Index, int player2Index)
    {
        bool p1Selected = player1Index == index;
        bool p2Selected = player2Index == index;
        
        if (p1Selected || p2Selected)
            return 4;
        
        return 2;
    }
    
    private void DrawBorder(SpriteBatch spriteBatch, Texture2D pixel, Rectangle box, Color color, int thickness)
    {
        spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, thickness), color);
        spriteBatch.Draw(pixel, new Rectangle(box.X, box.Bottom - thickness, box.Width, thickness), color);
        spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, thickness, box.Height), color);
        spriteBatch.Draw(pixel, new Rectangle(box.Right - thickness, box.Y, thickness, box.Height), color);
    }
    
    public int GetTotalCharacters() => _characters.Count;
    
    public bool IsCharacterUnlocked(int index)
    {
        if (index < 0 || index >= _characters.Count)
            return false;
        return _characters[index].IsUnlocked;
    }
    
    public CharacterData GetCharacter(int index)
    {
        if (index < 0 || index >= _characters.Count)
            return null;
        return _characters[index];
    }
}