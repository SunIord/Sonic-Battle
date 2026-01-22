using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System.IO;
using System.Collections.Generic;

namespace SonicBattleGame.GameStates;

public class CharacterPreview
{
    private Rectangle _previewArea;
    private GraphicsDevice _graphicsDevice;
    private bool _isLeftSide;
    private SpriteFont _font;
    
    private Dictionary<string, Texture2D> _characterPreviews;
    private Dictionary<string, Texture2D> _characterPreviewsShifted;
    private CharacterData _currentCharacter;
    
    public CharacterPreview(Rectangle previewArea, GraphicsDevice graphicsDevice, bool isLeftSide, SpriteFont font = null)
    {
        _previewArea = previewArea;
        _graphicsDevice = graphicsDevice;
        _isLeftSide = isLeftSide;
        _font = font;
        
        _characterPreviews = new Dictionary<string, Texture2D>();
        _characterPreviewsShifted = new Dictionary<string, Texture2D>();
    }
    
    private void LoadCharacterPreview(CharacterData character)
    {
        if (character == null || !character.IsUnlocked)
            return;
        
        if (_characterPreviews.ContainsKey(character.Name))
            return;
        
        if (string.IsNullOrEmpty(character.PreviewImagePath) || !File.Exists(character.PreviewImagePath))
            return;
        
        using var stream = File.OpenRead(character.PreviewImagePath);
        Texture2D original = Texture2D.FromStream(_graphicsDevice, stream);

        float scale = 0.56f;
        int newWidth = (int)(original.Width * scale);
        int newHeight = (int)(original.Height * scale);
        
        Texture2D resized = new Texture2D(_graphicsDevice, newWidth, newHeight);
        
        Color[] originalData = new Color[original.Width * original.Height];
        Color[] resizedData = new Color[newWidth * newHeight];
        
        original.GetData(originalData);
        
        float xRatio = (float)original.Width / newWidth;
        float yRatio = (float)original.Height / newHeight;
        
        for (int y = 0; y < newHeight; y++)
        {
            for (int x = 0; x < newWidth; x++)
            {
                int srcX = (int)(x * xRatio);
                int srcY = (int)(y * yRatio);
                resizedData[y * newWidth + x] = originalData[srcY * original.Width + srcX];
            }
        }
        
        resized.SetData(resizedData);
        original.Dispose();
        
        _characterPreviews[character.Name] = resized;
        
        _characterPreviewsShifted[character.Name] = ColorHelper.ApplyColorShiftToTexture(_graphicsDevice, resized);
    }
    
    private bool _shouldApplyColorShift = false;
    
    public void Update(CharacterData character, bool applyColorShift)
    {
        if (character == null || !character.IsUnlocked)
        {
            _currentCharacter = null;
            return;
        }
        
        if (_currentCharacter != character)
        {
            LoadCharacterPreview(character);
            _currentCharacter = character;
        }
        
        _shouldApplyColorShift = applyColorShift;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_currentCharacter == null || !_currentCharacter.IsUnlocked)
            return;
        
        if (!_characterPreviews.ContainsKey(_currentCharacter.Name))
            return;
        
        Texture2D preview = _shouldApplyColorShift && _characterPreviewsShifted.ContainsKey(_currentCharacter.Name) 
            ? _characterPreviewsShifted[_currentCharacter.Name] 
            : _characterPreviews[_currentCharacter.Name];
        
        int x = _previewArea.X + (_previewArea.Width - preview.Width) / 2;
        int y = _previewArea.Y + (_previewArea.Height - preview.Height) / 2;
        
        SpriteEffects flipEffect = _isLeftSide ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        
        spriteBatch.Draw(
            preview,
            new Vector2(x, y),
            null,
            Color.White,
            0f,
            Vector2.Zero,
            1f,
            flipEffect,
            0f
        );
        
        if (_font != null && !string.IsNullOrEmpty(_currentCharacter.DisplayName))
        {
            Vector2 textSize = _font.MeasureString(_currentCharacter.DisplayName);
            Vector2 textPosition = new Vector2(
                _previewArea.X + (_previewArea.Width - textSize.X) / 2,
                y + preview.Height + 20
            );
            
            spriteBatch.DrawString(
                _font,
                _currentCharacter.DisplayName,
                textPosition,
                Color.Yellow,
                0f,
                Vector2.Zero,
                1f,
                SpriteEffects.None,
                0f
            );
        }
    }
}