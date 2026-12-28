using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SonicBattleGame.Utils;
using System;
using System.Collections.Generic;

namespace SonicBattleGame.Graphics;

/// <summary>
/// Desenha a geometria de colisão por cima dos fighters, para depuração.
/// Ligado e desligado por Constants.SHOW_COLLISION_DEBUG; a detecção não depende dele.
/// </summary>
public class CollisionDebugRenderer : IDisposable
{
    private static readonly Color HurtboxColor = new Color(40, 120, 255);
    private static readonly Color HitboxColor = new Color(255, 30, 30);
    private const float FILL_OPACITY = 0.35f;
    
    private readonly GraphicsDevice _graphicsDevice;
    
    // Uma textura por raio, em tamanho real: esticar uma só borraria o contorno
    private readonly Dictionary<int, Texture2D> _circleTextures = new();
    
    public CollisionDebugRenderer(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }
    
    public void DrawHurtboxes(SpriteBatch spriteBatch, IReadOnlyList<Circle> circles)
    {
        DrawCircles(spriteBatch, circles, HurtboxColor);
    }
    
    public void DrawHitboxes(SpriteBatch spriteBatch, IReadOnlyList<Circle> circles)
    {
        DrawCircles(spriteBatch, circles, HitboxColor);
    }
    
    private void DrawCircles(SpriteBatch spriteBatch, IReadOnlyList<Circle> circles, Color color)
    {
        foreach (Circle circle in circles)
        {
            int radius = Math.Max(1, (int)MathF.Round(circle.Radius));
            spriteBatch.Draw(GetCircleTexture(radius), circle.Center - new Vector2(radius), color);
        }
    }
    
    /// <summary>
    /// Círculo branco com interior translúcido e contorno de 1 pixel; a cor vem do Draw.
    /// </summary>
    private Texture2D GetCircleTexture(int radius)
    {
        if (_circleTextures.TryGetValue(radius, out Texture2D texture))
            return texture;
        
        int size = radius * 2;
        var pixels = new Color[size * size];
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius));
                
                // Branco * opacidade = alpha pré-multiplicado, como o SpriteBatch espera
                if (distance <= radius)
                    pixels[y * size + x] = Color.White * (distance > radius - 1 ? 1f : FILL_OPACITY);
            }
        }
        
        texture = new Texture2D(_graphicsDevice, size, size);
        texture.SetData(pixels);
        _circleTextures[radius] = texture;
        return texture;
    }
    
    public void Dispose()
    {
        foreach (Texture2D texture in _circleTextures.Values)
            texture.Dispose();
        
        _circleTextures.Clear();
    }
}
