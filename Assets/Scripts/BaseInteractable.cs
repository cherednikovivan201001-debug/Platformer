using UnityEngine;

public abstract class BaseInteractable : MonoBehaviour
{
    protected bool _isOpen;
    [SerializeField] protected Collider2D _collider;
    protected virtual void Awake()
    {
        if (!_collider) _collider = GetComponent<Collider2D>();
    }
    public void Interact(GameObject interactor) => OnInteract(interactor);
    protected abstract void OnInteract(GameObject interactor);
}
