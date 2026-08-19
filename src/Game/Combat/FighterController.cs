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
    private bool _crouchWasPressed;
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
    
    public void Update()
    {
        KeyboardState keyboard = Keyboard.GetState();
        
        // Movimento horizontal
        bool leftPressed = keyboard.IsKeyDown(_leftKey);
        bool rightPressed = keyboard.IsKeyDown(_rightKey);
        
        if (leftPressed && !rightPressed)
        {
            _fighter.MoveLeft();
        }
        else if (rightPressed && !leftPressed)
        {
            _fighter.MoveRight();
        }
        else
        {
            _fighter.StopMoving();
        }
        
        // Pulo (apenas no press, não hold)
        bool jumpPressed = keyboard.IsKeyDown(_jumpKey);
        if (jumpPressed && !_jumpWasPressed)
        {
            _fighter.Jump();
        }
        _jumpWasPressed = jumpPressed;
        
        // Agachar (apenas no press)
        bool crouchPressed = keyboard.IsKeyDown(_crouchKey);
        if (crouchPressed && !_crouchWasPressed)
        {
            _fighter.Crouch();
        }
        _crouchWasPressed = crouchPressed;
        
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
        if (attackOPressed && !_attackOWasPressed)
        {
            _fighter.AttackO();
        }
        _attackOWasPressed = attackOPressed;
    }
}