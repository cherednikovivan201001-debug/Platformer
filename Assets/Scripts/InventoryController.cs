using System;
using UnityEngine;
using System.Collections.Generic;


public class InventoryController : MonoBehaviour
{
    [SerializeField] private List<InventoryCell> inventoryCells = new List<InventoryCell>();
    [SerializeField] private Transform cellsParent;
    [SerializeField] private GameObject inventoryPanel;
    private EventBoost _inet;

    private void Start()
    {
        if (!GameManager.Instance) return;
        _inet = GameManager.Instance.Inet;
        _inet._OnUIStateChanged += OnUIStateChanged;
        if (inventoryCells.Count == 0) PopulateCells();
        InetInventoryCell();
    }
    [SerializeField] private ItemCatalog catalog;
    private void OnDestroy()
    {
       if (_inet) _inet._OnUIStateChanged -= OnUIStateChanged;
    }

    private void InetInventoryCell()
    {
        for (int i = 0; i < inventoryCells.Count; i++)
            if (inventoryCells[i]) inventoryCells[i].Init(i, _inet);
    }

    private void SetItemIcon(ItemCatalog.ItemType type, int index)
    {
        if (catalog && inventoryCells != null && index >= 0 && index < inventoryCells.Count &&
            inventoryCells[index] && catalog.Items.TryGetValue(type, out var item))
            inventoryCells[index].SetItem(item.icon);
    }

    private void OnUIStateChanged(UIState state)
    {
        if (!inventoryPanel) return;

       if(state == UIState.inventory)
        {
            inventoryPanel.SetActive(true);
        }
        else
        {
            inventoryPanel.SetActive(false);
        }
    }

    private void PopulateCells()
    {
        Transform root = cellsParent != null ? cellsParent : transform;
        inventoryCells.Clear();

        for (int i = 0; i < root.childCount; i++)
        {
            if(root.GetChild(i).TryGetComponent<InventoryCell>(out InventoryCell cell))
            {
                inventoryCells.Add(cell);
            }
        }
    }

}



