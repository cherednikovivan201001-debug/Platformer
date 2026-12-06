using UnityEngine;

public class PausePanelController : MonoBehaviour
{
    private EventBoost _inet;

    [SerializeField] private GameObject _pausepanel;

    private void SetPanelState(GameState state)
    {
        bool isPaused = state == GameState.Paused;
        _pausepanel.SetActive(isPaused);
    }
}
