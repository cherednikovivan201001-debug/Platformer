using UnityEngine;

public class EconomyManager : MonoBehaviour
{
   public ItemCatalog _itemCatalog;

    private EventBoost _eventBoost;

    public void Inet(ItemCatalog c, EventBoost boost)
    {
        _itemCatalog = c;
        _eventBoost = boost;
    }
}


