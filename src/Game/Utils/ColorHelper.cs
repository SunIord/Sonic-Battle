using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;


namespace SonicBattleGame.Utils;

public static class ColorHelper
{
    // Aplica o efeito "change color effect by -10" do Scratch (Reduz o Hue em 18 graus)
    public static Color ApplyPlayer2ColorShift(Color originalColor)
    {
        // Converte RGB para HSL
        (float h, float s, float l) = RgbToHsl(originalColor);
        
        h -= 18f;
        
        // Normaliza o Hue (0-360)
        if (h < 0) h += 360f;
        
        // Converte de volta para RGB
        return HslToRgb(h, s, l, originalColor.A);
    }
    
    private static (float h, float s, float l) RgbToHsl(Color color)
    {
        float r = color.R / 255f;
        float g = color.G / 255f;
        float b = color.B / 255f;
        
        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float delta = max - min;
        
        float h = 0f;
        float s = 0f;
        float l = (max + min) / 2f;
        
        if (delta != 0)
        {
            s = l > 0.5f ? delta / (2f - max - min) : delta / (max + min);
            
            if (max == r)
                h = ((g - b) / delta) + (g < b ? 6f : 0f);
            else if (max == g)
                h = ((b - r) / delta) + 2f;
            else
                h = ((r - g) / delta) + 4f;
            
            h *= 60f;
        }
        
        return (h, s * 100f, l * 100f);
    }
    
    private static Color HslToRgb(float h, float s, float l, byte alpha = 255)
    {
        s /= 100f;
        l /= 100f;
        
        float c = (1f - Math.Abs(2f * l - 1f)) * s;
        float x = c * (1f - Math.Abs((h / 60f) % 2f - 1f));
        float m = l - c / 2f;
        
        float r = 0, g = 0, b = 0;
        
        if (h < 60)      { r = c; g = x; b = 0; }
        else if (h < 120) { r = x; g = c; b = 0; }
        else if (h < 180) { r = 0; g = c; b = x; }
        else if (h < 240) { r = 0; g = x; b = c; }
        else if (h < 300) { r = x; g = 0; b = c; }
        else             { r = c; g = 0; b = x; }
        
        return new Color(
            (byte)((r + m) * 255),
            (byte)((g + m) * 255),
            (byte)((b + m) * 255),
            alpha
        );
    }
    
    // Aplica shift de cor em toda a textura
    public static Texture2D ApplyColorShiftToTexture(GraphicsDevice graphicsDevice, Texture2D original)
    {
        Color[] pixels = new Color[original.Width * original.Height];
        original.GetData(pixels);
        
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].A > 0) // Apenas pixels não transparentes
            {
                pixels[i] = ApplyPlayer2ColorShift(pixels[i]);
            }
        }
        
        Texture2D shifted = new Texture2D(graphicsDevice, original.Width, original.Height);
        shifted.SetData(pixels);
        
        return shifted;
    }
}