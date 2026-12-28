using Microsoft.Xna.Framework;
using SonicBattleGame.Utils;
using System.Collections.Generic;

namespace SonicBattleGame.Graphics
{
    /// <summary>
    /// Representa uma região específica de uma textura com informações de origem (pivô).
    /// </summary>
    public class TextureRegion
    {
        /// <summary>
        /// Retângulo de origem na textura.
        /// </summary>
        public Rectangle SourceRect { get; }
        
        /// <summary>
        /// Ponto de origem (pivô) para rotação/escala.
        /// Este é o ponto CORRETO baseado nos offsets do seu JSON.
        /// </summary>
        public Vector2 Origin { get; }
        
        /// <summary>
        /// Nome identificador desta região (opcional).
        /// </summary>
        public string Name { get; }
        
        /// <summary>
        /// Área vulnerável neste frame, em pixels a partir do canto superior esquerdo dele
        /// (mesmo sistema de Origin). Null = não definida.
        /// </summary>
        public IReadOnlyList<Circle> Hurtboxes { get; init; }
        
        /// <summary>
        /// Área ofensiva neste frame, no mesmo sistema. Null = o golpe não acerta neste frame.
        /// </summary>
        public IReadOnlyList<Circle> Hitboxes { get; init; }
        
        /// <summary>
        /// Cria uma TextureRegion com origem centralizada.
        /// </summary>
        public TextureRegion(Rectangle sourceRect, string name = null)
        {
            SourceRect = sourceRect;
            Origin = new Vector2(sourceRect.Width / 2, sourceRect.Height / 2);
            Name = name;
        }
        
        /// <summary>
        /// Cria uma TextureRegion com origem personalizada.
        /// USAR ESTE CONSTRUTOR PARA SEUS OFFSETS DO JSON!
        /// </summary>
        public TextureRegion(Rectangle sourceRect, Vector2 origin, string name = null)
        {
            SourceRect = sourceRect;
            Origin = origin;
            Name = name;
        }
        
        /// <summary>
        /// Largura da região.
        /// </summary>
        public int Width => SourceRect.Width;
        
        /// <summary>
        /// Altura da região.
        /// </summary>
        public int Height => SourceRect.Height;
    }
}