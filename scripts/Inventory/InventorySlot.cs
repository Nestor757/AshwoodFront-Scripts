using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    private InventoryItem itemInThisSlot;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag.TryGetComponent(out InventoryItem dropedItem))
        {
            if (IsEmpty())
            {
                PutItemToThisSlot(dropedItem);
            }
            else
            {
                if (itemInThisSlot.GetItemSO() == dropedItem.GetItemSO())
                {
                    itemInThisSlot.IncreaceItemCount(dropedItem.GetItemCount(), out int remaningCount);
                    if (remaningCount != 0)
                    {
                        dropedItem.GetLastItemSlot().PutItemToThisSlot(dropedItem);
                        dropedItem.SetItemCount(remaningCount);
                    }
                    else
                    {
                        dropedItem.SetItemCount(0);
                    }
                }
                else
                {
                    dropedItem.GetLastItemSlot().PutItemToThisSlot(itemInThisSlot);
                    PutItemToThisSlot(dropedItem);
                }
            }
        }

    }

    public void PutItemToThisSlot(InventoryItem inventoryItem)
    {
        ConnectItemToSlot(inventoryItem);
        MoveItemToSlot(inventoryItem);
    }

    private void ConnectItemToSlot(InventoryItem inventoryItem)
    {
        SetItemForThisSlot(inventoryItem);
        inventoryItem.SetSlotForItem(this);
    }

    private void MoveItemToSlot(InventoryItem inventoryItem)
    {
        inventoryItem.transform.SetParent(transform);
        inventoryItem.transform.localPosition = Vector3.zero;
    }

    public void SetItemForThisSlot(InventoryItem newItem)
    {
        itemInThisSlot = newItem;
    }

    public bool IsEmpty()
    {
        if (itemInThisSlot == null)
        {
            return true;
        }
        return false;
    }

    public InventoryItem GetInventoryItem()
    {
        return itemInThisSlot;
    }
}
