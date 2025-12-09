
using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private ResourceSO itemSO;
    [SerializeField] private int itemCount;

    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI countText;

    private InventorySlot slotOfThisItem;
    private InventorySlot lastSlotOfThisItem;
    private Canvas mainCanvas;

    private void Start()
    {
        mainCanvas = GameManager.Instance.InventoryCanvas;
        itemImage.sprite = itemSO.icon;

        UpdateCoutnText();
    }

    private void Update()
    {
        if (itemCount <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void UpdateCoutnText()
    {
        countText.text = "x" + itemCount.ToString();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetParent(mainCanvas.transform);
      

        if (slotOfThisItem != null)
        {
            lastSlotOfThisItem = slotOfThisItem;
            slotOfThisItem.SetItemForThisSlot(null);
            SetSlotForItem(null);
        }

    }

    public void OnDrag(PointerEventData eventData)
    {
       
    }

    public void OnEndDrag(PointerEventData eventData)
    {
       
    }

    public void SetSlotForItem(InventorySlot newSlot)
    {
        slotOfThisItem = newSlot;
    }

    public void IncreaceItemCount(int newCount, out int remaningCount)
    {
        int finalCount = itemCount + newCount;
        if (finalCount > itemSO.maxCount)
        {
            remaningCount = finalCount - itemSO.maxCount;
            itemCount = itemSO.maxCount;
        }
        else
        {
            itemCount += newCount;
            remaningCount = 0;
        }

        UpdateCoutnText();
    }

    public void DecreaceItemCount(int decreseCount, out int cantDecreseAmmount)
    {
        if (decreseCount > itemCount)
        {
            cantDecreseAmmount = decreseCount - itemCount;
            SetItemCount(0);
        }
        else
        {
            itemCount -= decreseCount;
            cantDecreseAmmount = 0;
        }

        UpdateCoutnText();
    }


    public ResourceSO GetItemSO()
    {
        return itemSO;
    }

    public InventorySlot GetLastItemSlot()
    {
        return lastSlotOfThisItem;
    }

    public int GetItemCount()
    {
        return itemCount;
    }

    public void SetItemCount(int newCount)
    {
        itemCount = newCount;

        if (itemCount <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            UpdateCoutnText();
        }


    }

    public void Setup(ResourceSO newSO, int newCount)
    {
        itemSO = newSO;
        itemCount = newCount;

        UpdateCoutnText();
        itemImage.sprite = itemSO.icon;
    }
}


