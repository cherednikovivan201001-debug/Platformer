using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ItemCatalog", menuName = "ScriptableObjects/ItemCatalog", order = 1)]

public class ItemCatalog : ScriptableObject
{
    [System.Serializable] public struct ItemEntry
    {
     public ItemType Type;
     public ItemSO Item;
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
                    if (entry.Item != null && entry.Type != ItemType.None)
                    {
                        _rountineItems[entry.Type] = entry.Item;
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
        Miscellaneous, None = -1
    }
}

