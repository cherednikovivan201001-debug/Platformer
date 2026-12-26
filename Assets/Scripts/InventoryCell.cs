using UnityEngine;
using UnityEngine.UI;

public class InventoryCell : MonoBehaviour
{
    [SerializeField] private Button _button;

    [SerializeField] private Image _iconSlot;

    public int _cellIndex { get; private set; }

    private EventBoost _inet;

    public void Init(int index, EventBoost inet)
    {
        _cellIndex = index;
        _inet = inet;
        if (!_button) _button = GetComponent<Button>();
        if (_button) _button.onClick.AddListener(OnButtonClick);
    }

    public void SetItem(Sprite icon)
    {
        if (_iconSlot) _iconSlot.sprite = icon;
    }

    private void OnDestroy()
    {
        if (_button) _button.onClick.RemoveListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        _inet.CellButtonClick(_cellIndex);
    }


}


