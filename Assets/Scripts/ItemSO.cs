using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "ScriptableObjects/ItemSO", order = 1)]

public class ItemSO : ScriptableObject
{
    public ItemData data;

    public Sprite icon;
}

[System.Serializable]

public class ItemData
{
    public ItemCatalog.ItemType type;

    public int value;

    public int MaxStackSize;
}

