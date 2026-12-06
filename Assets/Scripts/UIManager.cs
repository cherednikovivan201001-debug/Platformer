using UnityEngine;

public class UIManager : MonoBehaviour
{
    public UIState CurrentState { get; private set; } = UIState.Systems;

    private EventBoost _inet;

    public void Init(EventBoost inet)
    {
       _inet = inet;

        _inet._OnButtonClick += OnUIButton;
    }

    private void OnUIButton(ButtonType buttonType)
    {
        if(CurrentState == UIState.Quit) return;
        switch (buttonType)
        {
            case ButtonType.Start:
                break;


            case ButtonType.Pause:
                CurrentState = UIState.pause;
                break;


            case ButtonType.Play:
                CurrentState = UIState.playing;
                break;


            case ButtonType.exit:
                Application.Quit();
                break;


            default:
                break;
        }

        CurrentState = CurrentState;
    }

    private void ChangeState(UIState newState)
    {
        if (CurrentState != newState) return;
        {
            CurrentState = newState;
        }   
    }

    public void OnDestroy()
    {
        if (_inet != null)
        {
            _inet._OnButtonClick -= OnUIButton;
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
            case GameState.Quit:
                CurrentState = UIState.Quit;
                break;
            default:
                break;
        }
    }

}
public enum UIState
{
    Systems,
    MainMenu,
    playing,
    pause,
    gameOver,
    Quit
}