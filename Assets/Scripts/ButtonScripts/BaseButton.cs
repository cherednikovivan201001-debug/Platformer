using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;


public class BaseButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private ButtonType _buttonType;

    [SerializeField] private Button _button;

    [SerializeField] private RectTransform _rectTransform;

    [SerializeField] private float _scaleFactor = 1.08f;

    [SerializeField] private float _scaleDuration = 0.2f;

    [SerializeField] private float _clickDuration = 0.1f;


    private Coroutine tween;
    private Vector3 original;

    private void Awake()
    {
        if (!_button) _button = GetComponent<Button>();
        if (!_rectTransform) _rectTransform = (RectTransform)transform;
        original = _rectTransform.localScale;
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
        if (tween != null) StopCoroutine(tween);
        _rectTransform.localScale = original;
    }

    private void Animate(float scale, float duration)
    {
        if (tween != null) StopCoroutine(tween);
        tween = StartCoroutine(ScaleTo(original * scale, duration));
    }

    private IEnumerator ScaleTo(Vector3 target, float duration)
    {
        var start = _rectTransform.localScale;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            _rectTransform.localScale = Vector3.Lerp(start, target, Mathf.SmoothStep(0, 1, t / duration));
            yield return null;
        }
        _rectTransform.localScale = target;
    }

    public void OnPointerEnter(PointerEventData data) => Animate(_scaleFactor, _scaleDuration);
    public void OnPointerExit(PointerEventData data) => Animate(1f, _scaleDuration);

    private void OnClick()
    {
        Animate(1f, _clickDuration);
        if (!GameManager.Instance)
            new GameObject("GameManager").AddComponent<GameManager>();
        GameManager.Instance.Inet.TriggerButtonClick(_buttonType);
    }
}

