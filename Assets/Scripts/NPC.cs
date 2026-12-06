using UnityEngine;

public class NPC : Character
{
    [SerializeField] private float _negativeWeight = -2;

    [SerializeField] private float _positiveWeight = 1;

    private BaseInteractable _currentinteractable;

    protected override void TickAI(float deltaTime)
    {
        if (Timer())
        {

        }
        else
        {
           //
        }
            FindInteractable();
    }

    protected override void TickPhysics(float fixedDeltaTime)
    {
        if (Timer())
        {
            Vector2 Move = new Vector2(_MoveDirection.x, _MoveDirection.y);
            _mover.Move(new Vector2(1, 0));
            
        }
    }
}
