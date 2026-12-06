using UnityEngine;

public class Enemy : Character
{
    public void Update()
    {
        Vector2 direction = new Vector2(-1, 0);

        Move(direction);
    }

    protected abstract void TickAI(float deltaTime)
    {

    }
}
