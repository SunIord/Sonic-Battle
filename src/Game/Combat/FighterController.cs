using Microsoft.Xna.Framework.Input;

namespace SonicBattleGame.Combat;

/// <summary>
/// Controla o input de um fighter.
/// </summary>
public class FighterController
{
    private Fighter _fighter;
    
    // Teclas
    private Keys _leftKey;
    private Keys _rightKey;
    private Keys _jumpKey;
    private Keys _crouchKey;
    private Keys _poseKey;
    private Keys _attackPKey;
    private Keys _attackOKey;
    
    // Estado anterior das teclas
    private bool _jumpWasPressed;
    private bool _poseWasPressed;
    private bool _attackPWasPressed;
    private bool _attackOWasPressed;
    
    public FighterController(Fighter fighter, Keys left, Keys right, Keys jump, Keys crouch, 
                            Keys pose, Keys attackP, Keys attackO)
    {
        _fighter = fighter;
        _leftKey = left;
        _rightKey = right;
        _jumpKey = jump;
        _crouchKey = crouch;
        _poseKey = pose;
        _attackPKey = attackP;
        _attackOKey = attackO;
    }
    
    /// <summary>
    /// Fim do round: ignora o teclado, como se o jogador tivesse soltado todas as teclas.
    /// </summary>
    public void Release(float deltaTime)
    {
        _fighter.StopMoving(deltaTime);
        _fighter.StandUp();
        _fighter.IsAttackOHeld = false;
        _fighter.IsCrouchHeld = false;
        _fighter.IsJumpHeld = false;
        _fighter.IsInputReleased = true;
    }
    
    /// <summary>
    /// Volta da pausa: uma tecla pressionada durante ela não vira pulo nem golpe.
    /// </summary>
    public void IgnoreHeldKeys()
    {
        KeyboardState keyboard = Keyboard.GetState();
        _jumpWasPressed = keyboard.IsKeyDown(_jumpKey);
        _poseWasPressed = keyboard.IsKeyDown(_poseKey);
        _attackPWasPressed = keyboard.IsKeyDown(_attackPKey);
        _attackOWasPressed = keyboard.IsKeyDown(_attackOKey);
    }
    
    public void Update(float deltaTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        
        // Movimento horizontal
        bool leftPressed = keyboard.IsKeyDown(_leftKey);
        bool rightPressed = keyboard.IsKeyDown(_rightKey);
        
        if (leftPressed && !rightPressed)
        {
            _fighter.Move(-1, deltaTime);
        }
        else if (rightPressed && !leftPressed)
        {
            _fighter.Move(1, deltaTime);
        }
        else
        {
            _fighter.StopMoving(deltaTime);
        }
        
        // Pulo (apenas no press, não hold)
        bool jumpPressed = keyboard.IsKeyDown(_jumpKey);
        _fighter.IsJumpHeld = jumpPressed;
        if (jumpPressed && !_jumpWasPressed)
        {
            _fighter.Jump();
        }
        _jumpWasPressed = jumpPressed;
        
        // Agachar (enquanto a tecla estiver segurada)
        _fighter.IsCrouchHeld = keyboard.IsKeyDown(_crouchKey);
        if (_fighter.IsCrouchHeld)
        {
            _fighter.Crouch();
        }
        else
        {
            _fighter.StandUp();
        }
        
        // Pose (apenas no press)
        bool posePressed = keyboard.IsKeyDown(_poseKey);
        if (posePressed && !_poseWasPressed)
        {
            _fighter.Pose();
        }
        _poseWasPressed = posePressed;
        
        // Attack P
        bool attackPPressed = keyboard.IsKeyDown(_attackPKey);
        if (attackPPressed && !_attackPWasPressed)
        {
            _fighter.AttackP();
        }
        _attackPWasPressed = attackPPressed;
        
        // Attack O
        bool attackOPressed = keyboard.IsKeyDown(_attackOKey);
        _fighter.IsAttackOHeld = attackOPressed;
        if (attackOPressed && !_attackOWasPressed)
        {
            _fighter.AttackO();
        }
        _attackOWasPressed = attackOPressed;
    }
}