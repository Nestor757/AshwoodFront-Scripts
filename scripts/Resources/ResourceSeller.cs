using System.Collections.Generic;
using UnityEngine;

public class ResourceSeller : MonoBehaviour
{
    [SerializeField] private ResourcePriceSO resourcePriceSO;

    private CoinsHandler coins;
    private Inventory inventory;

    private void Start()
    {
        coins = GameManager.Instance.Coins;
        inventory = GameManager.Instance.Inventory;
    }

    public void TrySellResource()
    {
            InventoryItem inventoryItem = inventory.GetItemByResourceSO(resourcePriceSO.InputResourceSO);

            if (inventoryItem.GetItemSO() == resourcePriceSO.InputResourceSO)
            {
                    coins.AddCoins(resourcePriceSO.sellPrice);
                    inventoryItem.DecreaceItemCount(1, out int cantDecreseAmmount);
            }
    }
}
