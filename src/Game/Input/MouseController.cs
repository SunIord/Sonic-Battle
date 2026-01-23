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
    
    public MouseController(CharacterGrid characterGrid, PlayerSelector player1Selector, PlayerSelector player2Selector)
    {
        _characterGrid = characterGrid;
        _player1Selector = player1Selector;
        _player2Selector = player2Selector;
    }
    
    public void Update(List<Rectangle> gridPositions)
    {
        MouseState mouseState = Mouse.GetState();
        Point mousePosition = new Point(mouseState.X, mouseState.Y);
        
        PlayerSelector activeSelector = _player1Selector.IsConfirmed ? _player2Selector : _player1Selector;
        
        if (activeSelector.IsConfirmed)
            return;
        
        bool hovering = false;
        
        for (int i = 0; i < gridPositions.Count; i++)
        {
            if (gridPositions[i].Contains(mousePosition))
            {
                hovering = true;
                
                // SEMPRE atualiza o índice (mesmo que bloqueado)
                activeSelector.SetCurrentIndex(i);
                
                // MAS só permite confirmar se for desbloqueado
                if (_characterGrid.IsCharacterUnlocked(i))
                {
                    bool leftButtonPressed = mouseState.LeftButton == ButtonState.Pressed;
                    
                    if (leftButtonPressed && !_leftButtonWasPressed)
                    {
                        activeSelector.ConfirmSelection();
                    }
                    
                    _leftButtonWasPressed = leftButtonPressed;
                }
                
                break;
            }
        }
        
        // Se não está sobre nenhum quadrado, reseta botão
        if (!hovering)
        {
            _leftButtonWasPressed = mouseState.LeftButton == ButtonState.Pressed;
        }
    }
}