using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Characters;
using SonicBattleGame.Utils;
using System.Collections.Generic;

namespace SonicBattleGame.GameStates;

public class CharacterPreview
{
    private Rectangle _previewArea;
    private GraphicsDevice _graphicsDevice;
    private bool _isLeftSide;
    private SpriteFont _font;
    
    private TextureAtlas _previewAtlas;
    private Dictionary<string, Texture2D> _shiftedTextures;
    private CharacterData _currentCharacter;
    private bool _shouldApplyColorShift = false;
    
    public CharacterPreview(Rectangle previewArea, GraphicsDevice graphicsDevice, bool isLeftSide, SpriteFont font = null)
    {
        _previewArea = previewArea;
        _graphicsDevice = graphicsDevice;
        _isLeftSide = isLeftSide;
        _font = font;
        
        _previewAtlas = TextureAtlasManager.Instance.GetAtlas("previews");
        _shiftedTextures = new Dictionary<string, Texture2D>();
    }
    
    private void CreateShiftedTexture(string characterName)
    {
        if (_shiftedTextures.ContainsKey(characterName))
            return;
        
        if (_previewAtlas == null)
            return;
        
        // Mapeia nome do personagem para nome no XML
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
        // Converte "Sonic" -> "sonic.png", "Tails" -> "tails.png", etc.
        return $"{characterName.ToLower()}.png";
    }
    
    public void Update(CharacterData character, bool applyColorShift)
    {
        if (character == null || !character.IsUnlocked)
        {
            _currentCharacter = null;
            return;
        }
        
        if (_currentCharacter != character)
        {
            _currentCharacter = character;
            
            if (applyColorShift)
            {
                CreateShiftedTexture(character.Name);
            }
        }
        
        _shouldApplyColorShift = applyColorShift;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_currentCharacter == null || !_currentCharacter.IsUnlocked)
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
}