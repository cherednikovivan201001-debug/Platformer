using UnityEngine;

public class UIManager : MonoBehaviour
{
    public UIState CurrentState { get; private set; } = UIState.Systems;

    private EventBoost _inet;

    public void Init(EventBoost inet)
    {
       _inet = inet;

        _inet._onGameStateChanged += OnGameStateChanged;
    }

    public void OnDestroy()
    {
        if (_inet != null)
        {
            _inet._onGameStateChanged -= OnGameStateChanged;
        }
    }

    public void OnGameStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.MainMenu:
                CurrentState = UIState.MainMenu;
                break;
            case GameState.Playing:
                CurrentState = UIState.playing;
                break;
            case GameState.Paused:
                CurrentState = UIState.pause;
                break;
            case GameState.GameOver:
                CurrentState = UIState.gameOver;
                break;
            case GameState.Systems:
                CurrentState = UIState.Systems;
                break;
            default:
                break;
        }
        _inet?.NotifyUIStateChanged(CurrentState);
    }

}
public enum UIState
{
    Systems,
    MainMenu,
    playing,
    pause,
    gameOver,
    quit,
    inventory
}


