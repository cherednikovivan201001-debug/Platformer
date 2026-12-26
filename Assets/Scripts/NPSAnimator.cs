using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NPSAnimator : MonoBehaviour
{
    [SerializeField] private Animator _npsanimator;

    [SerializeField] private List<SpriteRenderer> _npcPart;

    private const string _moveX = "SpeedX";

    private const string _moveY = "SpeedY";

    private string _State = "State";

    public void UpdateAnimation(float moveX, float moveY, string state)
    {
        _npsanimator.SetFloat(_moveX, moveX);
        _npsanimator.SetFloat(_moveY, moveY);
    }

    public void SetState(float state)
    {
        if(_npsanimator == null)
        {
            return;
        }

        _npsanimator.SetFloat(_State, state);
    }

    public void SetDirection()
    {

    }
}

