using DG.Tweening;
using TMPro;
using UnityEngine;

public class Door : BaseInteractable
{
    [SerializeField] private float _openAngle = 90f;

    [SerializeField] private float _openSpeed;

    private Tween _openTween;

    private Vector3 _defaultRotation;

    private bool _isOpen = false;

    protected override void OnInteract(GameObject interactor)
    {
        ToggleDoor();
        _collider.isTrigger = _isOpen;
        AnimateDoor();
    }

    private void ToggleDoor()   
    {
        _isOpen = !_isOpen;
        _collider.isTrigger = _isOpen;

    }

    private void AnimateDoor()
    {
        if(_openTween != null)
        {
            _openTween.Kill();
        }

        float targetAngle = _isOpen ? _openAngle : 0f;

        _openTween = transform.DORotate(new Vector3(0f, targetAngle, 0f), _openSpeed).SetEase(Ease.InOutSine);
    }
}
