using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TankData))]
public class TankSelectionVisual : MonoBehaviour
{
    [SerializeField] private Image tankImage;
    [SerializeField] private GameObject infoPanel;

    private TankData tankData;

    private void Start()
    {
        tankData = GetComponent<TankData>();
        tankImage.sprite = tankData.tankItemSO.icon;
    }

    public void OnTankSelected()
    {
        GameManager.Instance.TankSelectionMenu.SelectTank(tankData);
    }

    public TankData GetTankItemSO()
    {
        return tankData;
    }
}
