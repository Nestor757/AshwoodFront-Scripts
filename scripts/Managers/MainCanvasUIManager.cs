using UnityEngine;

public class MainCanvasUIManager : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject sellerPanel;
    private GameInput gameInput;

    private void Start()
    {
        gameInput = GameManager.Instance.GameInput;
        gameInput.OnExitUI += GameInput_OnExitUI;
    }

    private void GameInput_OnExitUI(object sender, System.EventArgs e)
    {
        if (shopPanel.activeSelf)
        {
            shopPanel.SetActive(false);
        }
        else if (sellerPanel.activeSelf)
        {
            sellerPanel.SetActive(false);
        }
        else if (shopPanel.activeSelf && sellerPanel.activeSelf)
        {
            CloseAll();
        }
    }

    public void OpenShopPanel()
    {
        shopPanel.SetActive(true);
        sellerPanel.SetActive(false);
    }

    public void OpenSellerPanel()
    {
        shopPanel.SetActive(false);
        sellerPanel.SetActive(true);
    }

    private void CloseAll()
    {
        shopPanel.SetActive(false);
        sellerPanel.SetActive(false);
    }
}
