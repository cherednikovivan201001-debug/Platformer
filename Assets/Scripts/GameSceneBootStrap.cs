using UnityEngine;

public class GameSceneBootStrap : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;

    [SerializeField] private PlayerCameracontroller _playerCameraController;

    private EventBoost _eventBoost;
    private void Awake()
    {
        _eventBoost = new EventBoost();

        _playerCameraController.Initialize(_eventBoost);
       
        _playerController.Initialize(_playerCameraController, _eventBoost);
    }
}
