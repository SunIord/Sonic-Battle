using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace SonicBattleGame.Utils;

/// <summary>
/// Círculo usado na detecção de colisão (o MonoGame não tem um pronto).
/// </summary>
public readonly struct Circle
{
    public Vector2 Center { get; }
    public float Radius { get; }
    
    public Circle(Vector2 center, float radius)
    {
        Center = center;
        Radius = radius;
    }
    
    /// <summary>
    /// Compara as distâncias ao quadrado, o que dispensa a raiz. Só encostar não conta.
    /// </summary>
    public bool Intersects(Circle other)
    {
        float radii = Radius + other.Radius;
        return Vector2.DistanceSquared(Center, other.Center) < radii * radii;
    }
    
    /// <summary>
    /// Indica se algum círculo de um grupo toca algum do outro.
    /// </summary>
    public static bool AnyIntersects(IReadOnlyList<Circle> first, IReadOnlyList<Circle> second)
    {
        foreach (Circle a in first)
        {
            foreach (Circle b in second)
            {
                if (a.Intersects(b)) return true;
            }
        }
        
        return false;
    }
}
