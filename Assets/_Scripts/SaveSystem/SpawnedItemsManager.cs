using System.Collections.Generic;
using UnityEngine;

public class SpawnedItemsManager : MonoBehaviour
{
    private HashSet<GameObject> itemsList;

    public static SpawnedItemsManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterItem(GameObject item)
    {
        if (itemsList.Add(item))
        {
            Debug.Log($"Item {item} added to list");
        }
        else
        {
            Debug.Log($"Items List already contains {item}");
        }
    }
}
