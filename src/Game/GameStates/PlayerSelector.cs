using Microsoft.Xna.Framework.Input;
using System;

namespace SonicBattleGame.GameStates;

public class PlayerSelector
{
    public int CurrentIndex { get; private set; }
    public bool IsConfirmed { get; private set; }
    
    private int _totalCharacters;
    private int _columns = 4;
    private CharacterGrid _characterGrid;
    
    private Keys _upKey;
    private Keys _downKey;
    private Keys _leftKey;
    private Keys _rightKey;
    private Keys _confirmKey;
    private Keys _cancelKey;
    
    private bool _upWasPressed;
    private bool _downWasPressed;
    private bool _leftWasPressed;
    private bool _rightWasPressed;
    private bool _confirmWasPressed;
    private bool _cancelWasPressed;
    
    public PlayerSelector(int totalCharacters, CharacterGrid characterGrid, Keys up, Keys down, Keys left, Keys right, Keys confirm, Keys cancel)
    {
        _totalCharacters = totalCharacters;
        _characterGrid = characterGrid;
        CurrentIndex = 0;
        IsConfirmed = false;
        
        _upKey = up;
        _downKey = down;
        _leftKey = left;
        _rightKey = right;
        _confirmKey = confirm;
        _cancelKey = cancel;
        
        // Teclas já seguradas ao entrar na tela (ex.: Space vindo do menu) não contam como press
        KeyboardState keyboard = Keyboard.GetState();
        _upWasPressed = keyboard.IsKeyDown(up);
        _downWasPressed = keyboard.IsKeyDown(down);
        _leftWasPressed = keyboard.IsKeyDown(left);
        _rightWasPressed = keyboard.IsKeyDown(right);
        _confirmWasPressed = keyboard.IsKeyDown(confirm);
        _cancelWasPressed = keyboard.IsKeyDown(cancel);
    }
    
    public void SetCurrentIndex(int index)
    {
        if (!IsConfirmed && index >= 0 && index < _totalCharacters)
        {
            CurrentIndex = index;
        }
    }
    
    public void ConfirmSelection()
    {
        if (!IsConfirmed && _characterGrid.IsCharacterUnlocked(CurrentIndex))
        {
            IsConfirmed = true;
        }
    }
    
    public void Update()
    {
        KeyboardState keyboard = Keyboard.GetState();
        
        bool confirmPressed = keyboard.IsKeyDown(_confirmKey);
        bool cancelPressed = keyboard.IsKeyDown(_cancelKey);
        
        if (confirmPressed && !_confirmWasPressed && !IsConfirmed)
        {
            if (_characterGrid.IsCharacterUnlocked(CurrentIndex))
            {
                IsConfirmed = true;
            }
        }
        
        if (cancelPressed && !_cancelWasPressed && IsConfirmed)
        {
            IsConfirmed = false;
        }
        
        _confirmWasPressed = confirmPressed;
        _cancelWasPressed = cancelPressed;
        
        if (IsConfirmed)
            return;
        
        bool upPressed = keyboard.IsKeyDown(_upKey);
        bool downPressed = keyboard.IsKeyDown(_downKey);
        bool leftPressed = keyboard.IsKeyDown(_leftKey);
        bool rightPressed = keyboard.IsKeyDown(_rightKey);
        
        if (upPressed && !_upWasPressed)
            MoveUp();
        if (downPressed && !_downWasPressed)
            MoveDown();
        if (leftPressed && !_leftWasPressed)
            MoveLeft();
        if (rightPressed && !_rightWasPressed)
            MoveRight();
        
        _upWasPressed = upPressed;
        _downWasPressed = downPressed;
        _leftWasPressed = leftPressed;
        _rightWasPressed = rightPressed;
    }
    
    private void MoveUp()
    {
        int row = CurrentIndex / _columns;
        if (row > 0)
        {
            int newIndex = CurrentIndex - _columns;
            if (newIndex >= 0)
                CurrentIndex = newIndex;
        }
    }
    
    private void MoveDown()
    {
        int newIndex = CurrentIndex + _columns;
        if (newIndex < _totalCharacters)
            CurrentIndex = newIndex;
    }
    
    private void MoveLeft()
    {
        int row = CurrentIndex / _columns;
        int col = CurrentIndex % _columns;
        
        int firstIndexInRow = row * _columns;
        int charsInRow = Math.Min(_columns, _totalCharacters - firstIndexInRow);
        
        if (col > 0)
        {
            CurrentIndex--;
        }
        else
        {
            // Wrap: volta para o último da fileira
            CurrentIndex = firstIndexInRow + charsInRow - 1;
        }
    }
    
    private void MoveRight()
    {
        int row = CurrentIndex / _columns;
        int col = CurrentIndex % _columns;
        
        int firstIndexInRow = row * _columns;
        int charsInRow = Math.Min(_columns, _totalCharacters - firstIndexInRow);
        
        if (col < charsInRow - 1)
        {
            CurrentIndex++;
        }
        else
        {
            // Wrap: volta para o primeiro da fileira
            CurrentIndex = firstIndexInRow;
        }
    }
}