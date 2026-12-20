using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ItemCatalog", menuName = "ScriptableObjects/ItemCatalog", order = 1)]

public class ItemCatalog : MonoBehaviour
{
    public struct ItemEntry
    {
     public ItemSO Type;
     public ItemType Item;
    }

    public List<ItemEntry> entries = new List<ItemEntry>();

    private Dictionary<ItemType, ItemSO> _rountineItems;

    public  Dictionary<ItemType, ItemSO> Items
    {
        get
        {
            if (_rountineItems == null)
            {
                _rountineItems = new Dictionary<ItemType, ItemSO>();
                foreach (var entry in entries)
                {
                    if (entry.Item != null && entry.Type != null)
                    {
                        _rountineItems[entry.Item] = entry.Type;
                    }
                }
            }
            return _rountineItems;
        }
    }

    public enum ItemType
    {
        Weapon,
        Armor,
        Consumable,
        Miscellaneous
    }
}
