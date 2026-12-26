using UnityEngine;

public class Enemy : Character
{
    protected override void TickAI(float deltaTime) => SetMoveDirection(Vector2.left);
    protected override void TickPhysics(float fixedDeltaTime) => Move(_MoveDirection);
}
