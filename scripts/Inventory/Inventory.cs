using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int slotCount = 6;
    [SerializeField] private InventorySlot slotPrefab;
    [SerializeField] private InventoryItem itemPrefab;
    [SerializeField] private Transform container;

    public List<InventorySlot> inventorySlotsList = new List<InventorySlot>();


    private void Start()
    {
        GenerateSlots(container, slotCount);
    }

    

    private void GenerateSlots(Transform slotContainer, int count)
    {
        for (int i = 0; i < count; i++) 
        {
            InventorySlot spawnedSlot = Instantiate(slotPrefab, slotContainer);
            inventorySlotsList.Add(spawnedSlot);
        }
    }

    private void AddNewItemToInventory(ResourceSO inventoryItemSO, int count)
    {
        InventoryItem createdItem = CreateNewItem(inventoryItemSO, count);
        InventorySlot emptySlot = GetEmptySlot();

        emptySlot.PutItemToThisSlot(createdItem);
    }

    public bool TryAddItemToInventory(ResourceSO itemSO, int count)
    {
        foreach (InventorySlot slot in inventorySlotsList)
        {
            if (!slot.IsEmpty() && slot.GetInventoryItem().GetItemSO() == itemSO) 
            {
                int remainingCount;
                slot.GetInventoryItem().IncreaceItemCount(count, out remainingCount);

                if(remainingCount > 0)
                {
                    return true;
                }

                count = remainingCount;
            }
        }

        InventorySlot emptySlot = GetEmptySlot();
        if (emptySlot != null)
        {
            InventoryItem newItem = CreateNewItem(itemSO, count);
            emptySlot.PutItemToThisSlot(newItem);
            return true;
        }
        return false;
    }

    public InventoryItem CreateNewItem(ResourceSO inventoryItemSO, int count)
    {
        InventoryItem createdItem = Instantiate(itemPrefab, transform);
        createdItem.Setup(inventoryItemSO, count);
        return createdItem;
    }

    public int GetItemCountBySO(ResourceSO itemSO)
    {
        int resultCount = 0;

        foreach (InventorySlot slot in inventorySlotsList)
        {
            InventoryItem slotItem = slot.GetInventoryItem();

            if (slotItem == null)
            {
                continue;
            }

            if (slotItem.GetItemSO() == itemSO)
            {
                resultCount += slotItem.GetItemCount();
            }
        }

        return resultCount;
    }

    public void SpendResource(ResourceSO itemSO, int spendCount)
    {
        foreach (InventorySlot slot in inventorySlotsList)
        {
            InventoryItem slotItem = slot.GetInventoryItem();

            if (slotItem == null)
            {
                continue;
            }

            if (slotItem.GetItemSO() == itemSO)
            {
                slotItem.DecreaceItemCount(spendCount, out int canDecreseCount);

                if (canDecreseCount > 0)
                {
                    continue;
                }
                else
                {
                    return;
                }
            }

           
        }
    }

    public InventorySlot GetEmptySlot()
    {
        foreach (InventorySlot slot in inventorySlotsList)
        {
            if (slot.IsEmpty())
            {
                return slot;
            }
        }

        return null;
    }

    public bool HasResourceForFurnace(List<FournaceRecipeSO> recipes)
    {
        foreach(InventorySlot slot in inventorySlotsList)
        {
            if (slot != null && !slot.IsEmpty())
            {
                InventoryItem item = slot.GetInventoryItem();
                if (item.GetItemCount() > 0 && item != null && item.GetItemSO() != null)
                {
                    foreach (FournaceRecipeSO recipe in recipes)
                    {
                        if (recipe.InputResourceSO == item.GetItemSO() && recipe != null)
                        {
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    public InventoryItem GetItemByResourceSO(ResourceSO resourceSO)
    {
        foreach (InventorySlot slot in inventorySlotsList)
        {
            if (!slot.IsEmpty())
            {
                InventoryItem InvemtoryItem = slot.GetInventoryItem();
                if (InvemtoryItem.GetItemSO() == resourceSO)
                {
                    return InvemtoryItem;
                }
            }
        }
        return null;
    }
}
