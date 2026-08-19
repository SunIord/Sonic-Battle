using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SonicBattleGame.Graphics;

/// <summary>
/// Representa um sprite visual com suas propriedades de renderização.
/// Baseado no Capítulo 8 do MonoGame.
/// </summary>
public class Sprite
{
    /// <summary>
    /// Gets or Sets a textura deste sprite.
    /// </summary>
    public Texture2D Texture { get; set; }
    
    /// <summary>
    /// Gets or Sets a região de origem da textura (source rectangle).
    /// </summary>
    public Rectangle? SourceRectangle { get; set; }
    
    /// <summary>
    /// Gets or Sets a máscara de cor a aplicar ao renderizar este sprite.
    /// </summary>
    public Color Color { get; set; } = Color.White;
    
    /// <summary>
    /// Gets or Sets a rotação em radianos.
    /// </summary>
    public float Rotation { get; set; } = 0.0f;
    
    /// <summary>
    /// Gets or Sets o fator de escala nos eixos x e y.
    /// </summary>
    public Vector2 Scale { get; set; } = Vector2.One;
    
    /// <summary>
    /// Gets or Sets o ponto de origem (relativo ao top-left do sprite).
    /// </summary>
    public Vector2 Origin { get; set; } = Vector2.Zero;
    
    /// <summary>
    /// Gets or Sets efeitos de sprite (flip).
    /// </summary>
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;
    
    /// <summary>
    /// Gets or Sets a profundidade da camada para ordenação.
    /// </summary>
    public float LayerDepth { get; set; } = 0.0f;
    
    /// <summary>
    /// Gets a largura do sprite (considerando escala).
    /// </summary>
    public float Width
    {
        get
        {
            if (SourceRectangle.HasValue)
                return SourceRectangle.Value.Width * Scale.X;
            if (Texture != null)
                return Texture.Width * Scale.X;
            return 0;
        }
    }
    
    /// <summary>
    /// Gets a altura do sprite (considerando escala).
    /// </summary>
    public float Height
    {
        get
        {
            if (SourceRectangle.HasValue)
                return SourceRectangle.Value.Height * Scale.Y;
            if (Texture != null)
                return Texture.Height * Scale.Y;
            return 0;
        }
    }
    
    /// <summary>
    /// Cria um sprite vazio.
    /// </summary>
    public Sprite() { }
    
    /// <summary>
    /// Cria um sprite com uma textura.
    /// </summary>
    public Sprite(Texture2D texture)
    {
        Texture = texture;
    }
    
    /// <summary>
    /// Cria um sprite com textura e cor.
    /// </summary>
    public Sprite(Texture2D texture, Color color)
    {
        Texture = texture;
        Color = color;
    }
    
    /// <summary>
    /// Define a origem do sprite para o centro.
    /// </summary>
    public void CenterOrigin()
    {
        if (SourceRectangle.HasValue)
        {
            Origin = new Vector2(SourceRectangle.Value.Width, SourceRectangle.Value.Height) * 0.5f;
        }
        else if (Texture != null)
        {
            Origin = new Vector2(Texture.Width, Texture.Height) * 0.5f;
        }
    }
    
    /// <summary>
    /// Desenha o sprite na posição especificada.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        if (Texture == null)
            return;
        
        // Calcular origin ajustada para flip horizontal
        Vector2 drawOrigin = Origin;
        
        if (SourceRectangle.HasValue && 
            (Effects & SpriteEffects.FlipHorizontally) != 0)
        {
            Rectangle rect = SourceRectangle.Value;
            float centerX = rect.Width / 2f;
            float difference = Origin.X - centerX;
            
            // Fórmula: espelha em relação ao centro
            drawOrigin = new Vector2(centerX - difference, Origin.Y);
        }
        
        spriteBatch.Draw(
            Texture,
            position,
            SourceRectangle,
            Color,
            Rotation,
            drawOrigin,  // Usa a origin ajustada
            Scale,
            Effects,
            LayerDepth
        );
    }
}