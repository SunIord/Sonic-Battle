using System;
using System.Collections.Generic;

namespace SonicBattleGame.Graphics
{
    /// <summary>
    /// Representa uma animação com frames baseados em TextureRegion.
    /// Substitui o AnimationData antigo.
    /// </summary>
    public class Animation
    {
        public string Name { get; set; }
        public List<TextureRegion> Frames { get; set; }
        public TimeSpan FrameDuration { get; set; }
        public bool Loop { get; set; }
        
        /// <summary>
        /// Duração própria de cada frame (opcional). Null = todos usam FrameDuration.
        /// </summary>
        public List<TimeSpan> FrameDurations { get; set; }
        
        /// <summary>
        /// Tempo de uma execução completa.
        /// </summary>
        public TimeSpan TotalDuration
        {
            get
            {
                TimeSpan total = TimeSpan.Zero;
                for (int i = 0; i < Frames.Count; i++)
                    total += GetFrameDuration(i);
                return total;
            }
        }
        
        public TimeSpan GetFrameDuration(int frameIndex)
        {
            return FrameDurations != null ? FrameDurations[frameIndex] : FrameDuration;
        }
        
        public Animation()
        {
            Frames = new List<TextureRegion>();
            FrameDuration = TimeSpan.FromMilliseconds(100);
            Loop = true;
        }
        
        public Animation(string name, List<TextureRegion> frames, TimeSpan frameDuration, bool loop = true)
        {
            Name = name;
            Frames = frames;
            FrameDuration = frameDuration;
            Loop = loop;
        }
        
        // Construtor conveniente com milissegundos
        public Animation(string name, List<TextureRegion> frames, float frameDurationMs, bool loop = true)
            : this(name, frames, TimeSpan.FromMilliseconds(frameDurationMs), loop)
        {
        }
    }
}