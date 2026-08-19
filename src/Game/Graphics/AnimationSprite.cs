using Microsoft.Xna.Framework;
using System;

namespace SonicBattleGame.Graphics
{
    /// <summary>
    /// Sprite animado que herda de Sprite e adiciona capacidade de animação.
    /// Baseado no Capítulo 9 do MonoGame, adaptado para seu projeto.
    /// </summary>
    public class AnimatedSprite : Sprite
    {
        // Controle de animação
        private Animation _animation;
        private int _currentFrameIndex;
        private TimeSpan _elapsedTime;
        private bool _isPlaying;
        
        /// <summary>
        /// Obtém ou define a animação atual.
        /// </summary>
        public Animation Animation
        {
            get => _animation;
            set
            {
                if (_animation == value) return;
                
                _animation = value;
                ResetAnimation();
            }
        }
        
        /// <summary>
        /// Obtém se a animação está em execução.
        /// </summary>
        public bool IsPlaying => _isPlaying;
        
        /// <summary>
        /// Obtém se a animação terminou (apenas para animações não-loop).
        /// </summary>
        public bool IsFinished => !_isPlaying && _animation != null && !_animation.Loop;
        
        /// <summary>
        /// Obtém o índice do frame atual.
        /// </summary>
        public int CurrentFrameIndex => _currentFrameIndex;
        
        /// <summary>
        /// Cria um novo sprite animado vazio.
        /// </summary>
        public AnimatedSprite() : base()
        {
            _isPlaying = true;
        }
        
        /// <summary>
        /// Cria um novo sprite animado com uma animação.
        /// </summary>
        public AnimatedSprite(Animation animation) : base()
        {
            Animation = animation;
            _isPlaying = true;
        }
        
        /// <summary>
        /// Reseta a animação para o primeiro frame.
        /// </summary>
        public void ResetAnimation()
        {
            _currentFrameIndex = 0;
            _elapsedTime = TimeSpan.Zero;
            
            if (_animation != null && _animation.Frames.Count > 0)
            {
                // Aplica o primeiro frame ao sprite
                ApplyFrame(_animation.Frames[0]);
            }
        }
        
        /// <summary>
        /// Aplica um frame específico ao sprite.
        /// </summary>
        private void ApplyFrame(TextureRegion frame)
        {
            // Atualiza o sprite com os dados do frame
            SourceRectangle = frame.SourceRect;
            Origin = frame.Origin; // ← PONTO CRÍTICO: usa o pivô correto!
        }
        
        /// <summary>
        /// Atualiza a animação baseada no tempo.
        /// </summary>
        public void Update(GameTime gameTime)
        {
            if (_animation == null || !_isPlaying || _animation.Frames.Count == 0)
                return;
            
            _elapsedTime += gameTime.ElapsedGameTime;
            
            // Avança frames conforme o tempo decorrido
            while (_elapsedTime >= _animation.FrameDuration)
            {
                _elapsedTime -= _animation.FrameDuration;
                _currentFrameIndex++;
                
                if (_currentFrameIndex >= _animation.Frames.Count)
                {
                    if (_animation.Loop)
                    {
                        _currentFrameIndex = 0;
                    }
                    else
                    {
                        _currentFrameIndex = _animation.Frames.Count - 1;
                        _isPlaying = false;
                        break;
                    }
                }
                
                // Aplica o novo frame
                ApplyFrame(_animation.Frames[_currentFrameIndex]);
            }
        }
        
        /// <summary>
        /// Inicia ou continua a animação.
        /// </summary>
        public void Play()
        {
            _isPlaying = true;
        }
        
        /// <summary>
        /// Pausa a animação.
        /// </summary>
        public void Pause()
        {
            _isPlaying = false;
        }
        
        /// <summary>
        /// Para a animação e reseta para o primeiro frame.
        /// </summary>
        public void Stop()
        {
            _isPlaying = false;
            ResetAnimation();
        }
        
        /// <summary>
        /// Vai para um frame específico.
        /// </summary>
        public void GoToFrame(int frameIndex)
        {
            if (_animation == null) return;
            
            _currentFrameIndex = Math.Clamp(frameIndex, 0, _animation.Frames.Count - 1);
            ApplyFrame(_animation.Frames[_currentFrameIndex]);
            _elapsedTime = TimeSpan.Zero;
        }
    }
}