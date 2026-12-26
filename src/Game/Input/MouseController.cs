using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SonicBattleGame.GameStates;
using System.Collections.Generic;

namespace SonicBattleGame.Input;

public class MouseController
{
    private CharacterGrid _characterGrid;
    private PlayerSelector _player1Selector;
    private PlayerSelector _player2Selector;
    
    private bool _leftButtonWasPressed;
    private Point _lastMousePosition;
    
    public MouseController(CharacterGrid characterGrid, PlayerSelector player1Selector, PlayerSelector player2Selector)
    {
        _characterGrid = characterGrid;
        _player1Selector = player1Selector;
        _player2Selector = player2Selector;
        
        MouseState mouseState = Mouse.GetState();
        _leftButtonWasPressed = mouseState.LeftButton == ButtonState.Pressed;
        _lastMousePosition = mouseState.Position;
    }
    
    public void Update(List<Rectangle> gridPositions)
    {
        MouseState mouseState = Mouse.GetState();
        Point mousePosition = new Point(mouseState.X, mouseState.Y);
        
        bool leftButtonPressed = mouseState.LeftButton == ButtonState.Pressed;
        bool clicked = leftButtonPressed && !_leftButtonWasPressed;
        bool moved = mousePosition != _lastMousePosition;
        
        _leftButtonWasPressed = leftButtonPressed;
        _lastMousePosition = mousePosition;
        
        // Mouse parado sobre um quadrado não pode sobrescrever a navegação pelo teclado
        if (!moved && !clicked)
            return;
        
        PlayerSelector activeSelector = _player1Selector.IsConfirmed ? _player2Selector : _player1Selector;
        
        if (activeSelector.IsConfirmed)
            return;
        
        for (int i = 0; i < gridPositions.Count; i++)
        {
            if (gridPositions[i].Contains(mousePosition))
            {
                // SEMPRE atualiza o índice (mesmo que bloqueado)
                activeSelector.SetCurrentIndex(i);
                
                // MAS só permite confirmar se for desbloqueado
                if (clicked && _characterGrid.IsCharacterUnlocked(i))
                {
                    activeSelector.ConfirmSelection();
                }
                
                break;
            }
        }
    }
}