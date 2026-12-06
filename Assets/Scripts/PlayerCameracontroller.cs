using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerCameracontroller : MonoBehaviour
{
    private EventBoost _eventBoost;

    private Vector3 _targetPosition;

    [SerializeField] private Vector3 _offset = new Vector3(0, 1, -10);
    public void Initialize(EventBoost eventBoost)
    {
       _eventBoost = eventBoost;
        _targetPosition =  _offset;
    }

    public void GetPlayerPosition(Vector3 position)
    {
        _targetPosition = position + _offset;
    }

    private void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, _targetPosition, Time.deltaTime * 5f);
    }

}
