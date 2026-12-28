using Microsoft.Xna.Framework;
using System;

namespace SonicBattleGame.Graphics
{
    /// <summary>
    /// Sprite animado que herda de Sprite e adiciona capacidade de animação.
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
                _isPlaying = true;
            }
        }
        
        /// <summary>
        /// Multiplica o ritmo da animação: 1 = os tempos do JSON, 2 = duas vezes mais rápido.
        /// </summary>
        public float PlaybackSpeed { get; set; } = 1f;
        
        /// <summary>
        /// Obtém se a animação está em execução.
        /// </summary>
        public bool IsPlaying => _isPlaying;
        
        /// <summary>
        /// Obtém se a animação terminou (apenas para animações não-loop).
        /// </summary>
        public bool IsFinished => !_isPlaying && _animation != null && !_animation.Loop
                                  && _currentFrameIndex >= _animation.Frames.Count - 1;
        
        /// <summary>
        /// Obtém o índice do frame atual.
        /// </summary>
        public int CurrentFrameIndex => _currentFrameIndex;
        
        /// <summary>
        /// Obtém o frame atual, ou null se não há animação.
        /// </summary>
        public TextureRegion CurrentFrame =>
            _animation != null && _currentFrameIndex < _animation.Frames.Count ? _animation.Frames[_currentFrameIndex] : null;
        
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
            _isPlaying = true;
            
            if (_animation != null && _animation.Frames.Count > 0)
            {
                ApplyFrame(_animation.Frames[0]);
            }
        }
        
        /// <summary>
        /// Aplica um frame específico ao sprite.
        /// </summary>
        private void ApplyFrame(TextureRegion frame)
        {
            SourceRectangle = frame.SourceRect;
            Origin = frame.Origin;
        }
        
        /// <summary>
        /// Atualiza a animação baseada no tempo.
        /// </summary>
        public void Update(GameTime gameTime)
        {
            if (_animation == null || !_isPlaying || _animation.Frames.Count == 0)
                return;
            
            _elapsedTime += gameTime.ElapsedGameTime * PlaybackSpeed;
            
            // CORREÇÃO: Usa um loop com limite para evitar travamentos
            int maxAdvances = 10; // Segurança contra loops infinitos
            int advances = 0;
            
            while (_elapsedTime >= _animation.GetFrameDuration(_currentFrameIndex) && advances < maxAdvances)
            {
                _elapsedTime -= _animation.GetFrameDuration(_currentFrameIndex);
                _currentFrameIndex++;
                advances++;
                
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
                        // CORREÇÃO: Não quebra o loop, apenas para de avançar
                        break;
                    }
                }
                
                // Aplica o novo frame
                ApplyFrame(_animation.Frames[_currentFrameIndex]);
            }
            
            // CORREÇÃO: Se não houve avanço, ainda aplica o frame atual (garantia)
            if (advances == 0 && _currentFrameIndex < _animation.Frames.Count)
            {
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
            // ResetAnimation religa _isPlaying, então precisa vir antes
            ResetAnimation();
            _isPlaying = false;
        }
        
        /// <summary>
        /// Vai para um frame específico.
        /// </summary>
        public void GoToFrame(int frameIndex)
        {
            if (_animation == null || _animation.Frames.Count == 0) return;
            
            _currentFrameIndex = Math.Clamp(frameIndex, 0, _animation.Frames.Count - 1);
            ApplyFrame(_animation.Frames[_currentFrameIndex]);
            _elapsedTime = TimeSpan.Zero;
        }
    }
}