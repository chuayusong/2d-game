using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public List<Item> items = new List<Item>();

    public void AddItem(Item item)
    {
        items.Add(item);
        Debug.Log("Picked up " + item.itemName);
        PrintInventory();
    }

    public void PrintInventory()
    {
        string inventoryString = "Inventory: ";
        foreach (Item item in items)
        {
            inventoryString += item.itemName + ", ";
        }
        Debug.Log(inventoryString);
    }
}
