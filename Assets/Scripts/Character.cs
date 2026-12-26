using Unity.VisualScripting;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [SerializeField] protected float _time = 1f;

    [SerializeField] protected NPSAnimator _animator;

    [SerializeField] protected Rigidbody2D _mover;


    protected Vector3 _MoveDirection;

    protected float _currentSpeed;

    protected float _timer = 0f;


    protected abstract void TickAI(float deltaTime);

    protected abstract void TickPhysics(float fixedDeltaTime);

    protected void Move(Vector2 direction)
    {
        if (!_mover) _mover = GetComponent<Rigidbody2D>();
        if (_mover) _mover.MovePosition(_mover.position + direction * Time.fixedDeltaTime);
    }

    protected virtual void TickAnim()
    {
       //
    }
    private void Update()
    {
        TickAI(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        TickPhysics(Time.fixedDeltaTime);
    }

    private void LateUpdate()
    {
        TickAnim();
    }

    protected bool Timer()
    {
        _timer += Time.deltaTime;
        if (_timer >= _time)
        {
            _timer = 0f;
            return true;
        }
        return false;
    }

    protected void SetSpeed()
    {
        _currentSpeed = _MoveDirection.magnitude;
    }

    protected void SetMoveDirection(Vector3 vector5)
    {
        _MoveDirection = vector5;
    }

    protected int GetDirection()
    {
        return 1;
    }


}

