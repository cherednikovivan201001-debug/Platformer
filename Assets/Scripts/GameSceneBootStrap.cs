using UnityEngine;

public class GameSceneBootStrap : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;

    [SerializeField] private PlayerCameracontroller _playerCameraController;

    private EventBoost _eventBoost;
    private void Awake()
    {
        if (!GameManager.Instance) new GameObject("GameManager").AddComponent<GameManager>();
        _eventBoost = GameManager.Instance.Inet;

        _playerCameraController.Initialize(_eventBoost);
       
        _playerController.Initialize(_playerCameraController, _eventBoost);
    }
}

