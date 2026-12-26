#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static ItemCatalog;

[CustomEditor(typeof(ItemCatalog))]
public class ItemCatalogSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(8);

        if (GUILayout.Button("Sync Keys From Items", GUILayout.Height(30)))
        {
            SyncKeys((ItemCatalog)target);
        }
    }

    private static void SyncKeys(ItemCatalog catalog)
    {
        Undo.RecordObject(catalog, "Sync Item Catalog Keys");

        var seen = new HashSet<ItemType>();
        var duplicates = new List<string>();

        for (int i = 0; i < catalog.entries.Count; i++)
        {
            var entry = catalog.entries[i];

            if (entry.Item == null || entry.Item.data == null)
            {
                entry.Type = ItemType.None;
                catalog.entries[i] = entry;
                continue;
            }

            var itemType = entry.Item.data.type;
            entry.Type = itemType;
            catalog.entries[i] = entry;

            if (itemType == ItemType.None)
            {
                duplicates.Add($"[{i}] {entry.Item.name} -> None");
            }
            else if (!seen.Add(itemType))
            {
                duplicates.Add($"[{i}] {itemType} ({entry.Item.name})");
            }
        }

        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();

        if (duplicates.Count > 0)
        {
            Debug.LogWarning(
                $"[ItemCatalogSO] ����� ����������������, �� ���� ��������/�����:\n{string.Join("\n", duplicates)}",
                catalog);
        }
        else
        {
            Debug.Log($"[ItemCatalogSO] ����� ���������������� ({catalog.entries.Count} �������).", catalog);
        }
    }
}
#endif
