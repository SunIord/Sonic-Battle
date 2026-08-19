using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System;
using System.Collections.Generic;

namespace SonicBattleGame.GameStates;

public class CharacterPreview : IDisposable
{
    private Rectangle _previewArea;
    private GraphicsDevice _graphicsDevice;
    private bool _isLeftSide;
    private SpriteFont _font;
    
    private TextureAtlas _previewAtlas;
    private Dictionary<string, Texture2D> _shiftedTextures;
    private CharacterData _currentCharacter;
    private bool _shouldApplyColorShift = false;
    private bool _disposed = false;
    
    public CharacterPreview(Rectangle previewArea, GraphicsDevice graphicsDevice, bool isLeftSide, SpriteFont font = null)
    {
        _previewArea = previewArea;
        _graphicsDevice = graphicsDevice;
        _isLeftSide = isLeftSide;
        _font = font;
        
        _previewAtlas = TextureAtlasManager.Instance.GetAtlas(Constants.ATLAS_PREVIEWS);
        _shiftedTextures = new Dictionary<string, Texture2D>();
    }
    
    private void CreateShiftedTexture(string characterName)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CharacterPreview));
        
        if (_shiftedTextures.ContainsKey(characterName))
            return;
        
        if (_previewAtlas == null)
            return;
        
        string xmlName = GetXmlSpriteName(characterName);
        
        if (!_previewAtlas.HasRegion(xmlName))
            return;
        
        Rectangle sourceRegion = _previewAtlas.GetRegion(xmlName);
        
        Color[] originalData = new Color[sourceRegion.Width * sourceRegion.Height];
        _previewAtlas.Texture.GetData(0, sourceRegion, originalData, 0, originalData.Length);
        
        Color[] shiftedData = new Color[originalData.Length];
        for (int i = 0; i < originalData.Length; i++)
        {
            if (originalData[i].A > 0)
            {
                shiftedData[i] = ColorHelper.ApplyPlayer2ColorShift(originalData[i]);
            }
            else
            {
                shiftedData[i] = originalData[i];
            }
        }
        
        Texture2D shiftedTexture = new Texture2D(_graphicsDevice, sourceRegion.Width, sourceRegion.Height);
        shiftedTexture.SetData(shiftedData);
        
        _shiftedTextures[characterName] = shiftedTexture;
    }
    
    private string GetXmlSpriteName(string characterName)
    {
        return $"{characterName.ToLower()}.png";
    }
    
    public void Update(CharacterData character, bool applyColorShift)
    {
        if (_disposed)
            return;
        
        if (character == null || !character.IsUnlocked)
        {
            ClearCurrentPreview();
            return;
        }
        
        bool characterChanged = (_currentCharacter != character);
        bool colorShiftChanged = (_shouldApplyColorShift != applyColorShift);
        
        if (characterChanged || colorShiftChanged)
        {
            _currentCharacter = character;
            _shouldApplyColorShift = applyColorShift;
            
            if (applyColorShift)
            {
                CreateShiftedTexture(character.Name);
            }
            else if (_currentCharacter != null && _shiftedTextures.ContainsKey(_currentCharacter.Name))
            {
                _shiftedTextures[_currentCharacter.Name]?.Dispose();
                _shiftedTextures.Remove(_currentCharacter.Name);
            }
        }
        
        _shouldApplyColorShift = applyColorShift;
    }
    
    private void ClearCurrentPreview()
    {
        _currentCharacter = null;
        _shouldApplyColorShift = false;
    }
    
    public void ClearAllShiftedTextures()
    {
        if (_disposed)
            return;
        
        foreach (var kvp in _shiftedTextures)
        {
            if (kvp.Value != null && !kvp.Value.IsDisposed)
            {
                kvp.Value.Dispose();
            }
        }
        _shiftedTextures.Clear();
    }
    
    public void ClearShiftedTexture(string characterName)
    {
        if (_disposed)
            return;
        
        if (_shiftedTextures.ContainsKey(characterName))
        {
            _shiftedTextures[characterName]?.Dispose();
            _shiftedTextures.Remove(characterName);
        }
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_disposed || _currentCharacter == null || !_currentCharacter.IsUnlocked)
            return;
        
        if (_previewAtlas == null)
            return;
        
        string xmlName = GetXmlSpriteName(_currentCharacter.Name);
        
        if (!_previewAtlas.HasRegion(xmlName))
            return;
        
        Rectangle sourceRegion = _previewAtlas.GetRegion(xmlName);
        
        float targetScale = 0.56f;
        int scaledWidth = (int)(sourceRegion.Width * targetScale);
        int scaledHeight = (int)(sourceRegion.Height * targetScale);
        
        int x = _previewArea.X + (_previewArea.Width - scaledWidth) / 2;
        int y = _previewArea.Y + (_previewArea.Height - scaledHeight) / 2;
        
        SpriteEffects flipEffect = _isLeftSide ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        
        if (_shouldApplyColorShift && _shiftedTextures.ContainsKey(_currentCharacter.Name))
        {
            Texture2D shiftedTexture = _shiftedTextures[_currentCharacter.Name];
            Rectangle destRect = new Rectangle(x, y, scaledWidth, scaledHeight);
            spriteBatch.Draw(shiftedTexture, destRect, null, Color.White, 0f, Vector2.Zero, flipEffect, 0f);
        }
        else
        {
            Rectangle destRect = new Rectangle(x, y, scaledWidth, scaledHeight);
            spriteBatch.Draw(_previewAtlas.Texture, destRect, sourceRegion, Color.White, 0f, Vector2.Zero, flipEffect, 0f);
        }
        
        if (_font != null && !string.IsNullOrEmpty(_currentCharacter.DisplayName))
        {
            float textScale = 1.2f;
            Vector2 textSize = _font.MeasureString(_currentCharacter.DisplayName) * textScale;
            
            Vector2 textPosition = new Vector2(
                _previewArea.X + (_previewArea.Width - textSize.X) / 2,
                y + scaledHeight + 25
            );
            
            Vector2 shadowOffset = new Vector2(2, 2);
            spriteBatch.DrawString(
                _font,
                _currentCharacter.DisplayName,
                textPosition + shadowOffset,
                Color.Black,
                0f,
                Vector2.Zero,
                textScale,
                SpriteEffects.None,
                0f
            );
            
            spriteBatch.DrawString(
                _font,
                _currentCharacter.DisplayName,
                textPosition,
                new Color(255, 215, 0),
                0f,
                Vector2.Zero,
                textScale,
                SpriteEffects.None,
                0f
            );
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
            ClearAllShiftedTextures();
        }
        
        _disposed = true;
    }
    
    ~CharacterPreview()
    {
        Dispose(false);
    }
}