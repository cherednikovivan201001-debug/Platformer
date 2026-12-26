using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector3 = UnityEngine.Vector3;

public class PlayerController : MonoBehaviour
{ 
    private EventBoost _inet;

    private PlayerCameracontroller _playerCameraController;

    [SerializeField] private Transform _legs;

    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private PlayerMoveController _playerMoveController;

    private float _timer = 0f;

    private float _checkDelay = 0.2f;

    private float _checkDistance = 0.2f;

    private bool _isGrounded = false;


    private void FixedUpdate()
    {
        _timer += Time.fixedDeltaTime;
        
        if(_timer >= _checkDelay)
        {
            CheckForGround();
            _timer = 0;
        }

        CheckForGround();
    }

    private void Update()
    {
        _playerCameraController.GetPlayerPosition(transform.position);
    }

    private void OnEnable()
    {
       if (!GameManager.Instance) new GameObject("GameManager").AddComponent<GameManager>();
       _inet = GameManager.Instance.Inet;
       _inet._OnMoveCallBack += OnMovePressed;
       _inet._OnJump += OnJumpPressed;
       _inet._OnLookCallBack += OnLookPressed;
       _inet._OnInteract += OnInteractPressed;
       
    }

    private void OnDisable()
    {
        if (!_inet) return;
        _inet._OnMoveCallBack -= OnMovePressed;
        _inet._OnJump -= OnJumpPressed;
        _inet._OnLookCallBack -= OnLookPressed;
        _inet._OnInteract -= OnInteractPressed;
    }
     public void Initialize(PlayerCameracontroller cameraController, EventBoost eventBoost)
     {
        _playerCameraController = cameraController;

        _inet = eventBoost;

        

        
     }
    private void OnMovePressed(Vector2 moveInput)
    {
        _playerMoveController.OnMovePressed(moveInput);
    }

    private void OnLookPressed(Vector2 look)
    {
        _playerMoveController.OnMovePressed(look);
    }

    public void OnJumpPressed()
    {
        _playerMoveController.OnJumpPressed();
    }

    public void OnInteractPressed()
    {
        foreach (var hit in Physics2D.OverlapCircleAll(transform.position, 1.5f))
        {
            var target = hit.GetComponentInParent<BaseInteractable>();
            if (!target) continue;
            target.Interact(gameObject);
            break;
        }
    }

    public void OnPausePressed()
    {
        _inet.TriggerPause();
    }

    private void CheckForGround()
    {
        bool Hit = Physics2D.Raycast(_legs.position, Vector2.down, _checkDistance, _groundLayer);

        if (Hit != _isGrounded)
        {
           _isGrounded = Hit;
        }
        else
        {
            if(_isGrounded)
            {
                _isGrounded = false;
            }
        }
    }

    private void NotifyGrounded()
    {
        _playerMoveController.SetGrounded(_isGrounded);
    }
}

