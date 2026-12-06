using Unity.VisualScripting;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] protected float _time = 1f;

    [SerializeField] protected NPCAnimator _animator;

    [SerializeField] protected CharacterMover _mover;


    protected Vector3 _MoveDirection;

    protected float _currentSpeed;

    protected float _timer = 0f;


    protected abstract void TickAI(float deltaTime);

    protected abstract TickPhysics(float fixedDeltaTime);

    protected abstract Vector3 GetDirection();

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
        _currentSpeed = Stan;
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
