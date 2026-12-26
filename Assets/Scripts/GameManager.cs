using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private EventBoost _inet;

    [SerializeField] private PlayerInputManager _inputmen;

    [SerializeField] private UIManager _uiManager;

    [SerializeField] private EconomyManager _economyManager;

    [SerializeField] private ItemCatalog ItemCatalog;

    private GameState _gameState = GameState.Systems;

    public GameState CurrentGameState => _gameState;

    public EventBoost Inet => _inet;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (!_inet) _inet = gameObject.AddComponent<EventBoost>();
        if (_inputmen) _inputmen.Init(_inet);
        if (_uiManager) _uiManager.Init(_inet);
        if (_economyManager) _economyManager.Inet(ItemCatalog, _inet);
        _inet._OnButtonClick += OnUiButton;
        _inet._OnEscape += PauseRequest;
        _inet._OnPause += PauseRequest;
        _inet._onGameStateRequest += OnStateRequest;
        AudioListener.volume = PlayerPrefs.GetFloat("MenuVolume", AudioListener.volume);
        var scene = SceneManager.GetActiveScene().name;
        if (scene == SceneList._mainSceneName) _gameState = GameState.MainMenu;
        else if (scene == SceneList._playingSceneName) _gameState = GameState.Playing;
        else OnStateRequest(GameState.MainMenu);
    }

    private void PauseRequest()
    {
        if (_gameState == GameState.Playing) OnStateRequest(GameState.Paused);
        else if (_gameState == GameState.Paused) OnStateRequest(GameState.Playing);
    }
    private void OnUiButton(ButtonType type)
    {
        switch (type)
        {
            case ButtonType.Start:
                OnStateRequest(GameState.Playing);
                break;

            case ButtonType.Info:
                break;

            case ButtonType.Settings:
                OpenSettings();
                break;

            case ButtonType.Exit:
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                break;

            case ButtonType.MainMenu:
                OnStateRequest(GameState.MainMenu);
                break;

        }
    }

    private CanvasGroup settingsBlock;
    private bool wasInteractable;

    private void OpenSettings()
    {
        if (settingsBlock) return;
        var canvas = FindFirstObjectByType<Canvas>();
        if (!canvas) return;
        if (!canvas.TryGetComponent(out settingsBlock))
            settingsBlock = canvas.gameObject.AddComponent<CanvasGroup>();
        wasInteractable = settingsBlock.interactable;
        settingsBlock.interactable = false;
    }

    private void OnGUI()
    {
        if (!settingsBlock) return;
        float scale = Mathf.Min(Screen.width / 420f, Screen.height / 320f);
        var previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width / 2f, Screen.height / 2f, 0), Quaternion.identity, Vector3.one * scale);
        GUI.DrawTexture(new Rect(-Screen.width/scale, -Screen.height/scale, Screen.width*2/scale, Screen.height*2/scale), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, new Color(.03f,.04f,.1f,.95f), 0, 0);
        GUI.Label(new Rect(-150,-125,300,42), "Настройки", new GUIStyle(GUI.skin.label) { fontSize = 26 });
        GUI.Label(new Rect(-150,-65,300,30), $"Громкость   {Mathf.RoundToInt(AudioListener.volume*100)}%");
        AudioListener.volume = GUI.HorizontalSlider(new Rect(-150,-32,300,24), AudioListener.volume, 0, 1);
        bool fullscreen = GUI.Toggle(new Rect(-150,5,300,30), Screen.fullScreen, " Полный экран");
        if (fullscreen != Screen.fullScreen) Screen.fullScreen = fullscreen;
        if (GUI.Button(new Rect(-150,65,300,42), "Назад") ||
            (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape))
        {
            PlayerPrefs.SetFloat("MenuVolume", AudioListener.volume);
            PlayerPrefs.Save();
            settingsBlock.interactable = wasInteractable;
            settingsBlock = null;
        }
        GUI.matrix = previous;
    }
    private void ChangeGameState(float timeScale)
    {
        
    }   
    private void OnDestroy()
    {

    }

    private void OnStateRequest(GameState newState)
    {
        if (_gameState == newState) return;

        switch (newState)
        {
            case GameState.Playing:
                if (_gameState != GameState.Paused) LoadtoScene(SceneList._playingSceneName);
                break;

            case GameState.MainMenu:
                LoadtoScene(SceneList._mainSceneName);  
                break;

            case GameState.Paused:
                if (_gameState == GameState.GameOver || _gameState == GameState.MainMenu) return;
                break;
            case GameState.GameOver:
                break;

        }
        Time.timeScale = newState == GameState.Paused ? 0f : 1f;
        _inet.NotifyGameStateChange(newState);
        _gameState = newState;
    }

    private void LoadtoScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        MainMenu,
        Systems,
    }






