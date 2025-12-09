using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventoryUI;

    private bool inventoryIsOpen;
    private GameInput gameInput;

    private void Start()
    {
        gameInput = GameManager.Instance.GameInput;
        gameInput.OnExitUI += GameInput_OnExitUI;
        gameInput.OnOpeningInventory += GameInput_OnOpeningInventory;

        inventoryIsOpen = false;
        
        inventoryUI.SetActive(inventoryIsOpen);
    }

    

    private void GameInput_OnOpeningInventory(object sender, System.EventArgs e)
    {
        if (inventoryIsOpen == false)
        {
            ShowInventory();
        }
    }
   

    private void GameInput_OnExitUI(object sender, System.EventArgs e)
    {
        CloseInventory();
    }

    private void CloseInventory()
    {
        inventoryIsOpen = false;
        
        inventoryUI.SetActive(inventoryIsOpen);
    }

    private void ShowInventory()
    {
        inventoryIsOpen = true;
        
        inventoryUI.SetActive(inventoryIsOpen);
    }

    private void OnDestroy()
    {
        if (gameInput != null)
        {
            gameInput.OnExitUI -= GameInput_OnExitUI;
        }
    }
}