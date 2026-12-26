using JetBrains.Annotations;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EventBoost : MonoBehaviour
{
    public  event Action<Vector2> _OnMoveCallBack;

    public  event Action<Vector2> _OnLookCallBack;

    public  event Action  _OnJump;

    public  event Action  _OnDance;

    public event Action<bool> _OnAttack;

    public event Action<bool> _OnSprint;

    public event Action<ButtonType> _OnButtonClick;

    public event Action<GameState> _onGameStateChanged;

    public event Action<GameState> _onGameStateRequest;

    public event Action<int> OnCellClick;
    public event Action<UIState> _OnUIStateChanged;
    public void CellButtonClick(int index) => OnCellClick?.Invoke(index);
    public void NotifyUIStateChanged(UIState state) => _OnUIStateChanged?.Invoke(state);

    public event Action _OnInteract;

    public event Action _OnPause;

    public event Action _OnEscape;

    public void TriggerButtonClick(ButtonType buttonType)
    {
        _OnButtonClick?.Invoke(buttonType);
    }

    public void TriggerMove(Vector2 Kostya)
    {
        _OnMoveCallBack?.Invoke(Kostya);
    }

    public void TriggerLook(Vector2 Lesha)
    {
        _OnLookCallBack?.Invoke(Lesha);
    }

    public void TriggerJump()
    {
        _OnJump?.Invoke();
    }

    public void TriggerDance()
    {
        _OnDance?.Invoke();
    }

    public void TriggerSprint(bool isrunning)
    {
        _OnSprint?.Invoke(isrunning);
    }

    public void TriggerAttack(bool isattacking)
    {
        _OnAttack?.Invoke(isattacking);
    }

    public void TriggerInteract()
    {
        _OnInteract?.Invoke();
    }

    public void TriggerPause()
    {
        _OnPause?.Invoke();
    }

    public void NotifyGameStateChange(GameState state)
    {
       _onGameStateChanged?.Invoke(state);
    }
}
                                                
