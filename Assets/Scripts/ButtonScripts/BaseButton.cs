using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;
using Sequence = DG.Tweening.Sequence;

public class BaseButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private ButtonType _buttonType;

    [SerializeField] private Button _button;

    [SerializeField] private RectTransform _rectTransform;

    [SerializeField] private float _scaleFactor = 1.2f;

    [SerializeField] private float _scaleDuration = 0.2f;

    [SerializeField] private float _clickDuration = 3f;


    private EventBoost _eventBoost;

    private Tween _scaleTween;  

    private Sequence _clickSequence;

    private void OnEnable()
    {
        _eventBoost = GameManager.Instance.Inet;
        
        _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
      PlayClick();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {                       
        _scale?.Kill();
        _scaleTween = _rectTransform.DOScale(_scaleFactor, _scaleDuration)
                 .SetEase(Ease.OutQuad)
                 .SetUpdate(true)
                 .SetLink(gameObject);
    }

    private void PlayClick()
    {
        _clickSequence?.Kill();
        _button.interactable = false;

        _clickSequence = DOTween.Sequence()
                         .SetUpdate(true)
                         .SetLink(gameObject)
                         .Append(_rectTransform.DOScale(0f, _clickDuration)
                         .OnComplete((() => { SendClickEvent(); }));
    }

    private void SendClickEvent()
    {
        _eventBoost.TriggerButtonClick(_buttonType);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _scaleTween = _rectTransform.DOScale(_scaleFactor, _clickDuration)
                 .SetEase(Ease.InQuad)
                 .SetUpdate(true)
                 .SetLink(gameObject);
                 
    }

    private void SwapSprite(bool Isclicked)
    {
        if (Isclicked)
        {
            _image.sprite = _clickSprite;
        }
        else
        {
            _image.sprite = _defaultSprite;
        }
        
    }
}
