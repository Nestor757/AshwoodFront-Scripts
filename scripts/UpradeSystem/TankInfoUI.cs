using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TankInfoUI : MonoBehaviour
{
    [Header("UI parts")]
    [SerializeField] private Transform statsGrid;
    [SerializeField] private Image iconTank;
    [SerializeField] private TextMeshProUGUI nameTank;
    
    [Header("Data")]
    [SerializeField] private TankSelectionVisual tankVisual;
    [SerializeField] private StatUIBlock statUIBlockPrefab;

    public void Setup(TankData tankData)
    {
        nameTank.text = tankData.tankItemSO.nameTank;
        iconTank.sprite = tankData.tankItemSO.icon;

        ClearGrid();
         
        foreach (TankStatLevels tankStatLevels in tankData.tankItemSO.tankStatsSO.statLevels)
        {
            StatUIBlock spawnedStatUIBlock = Instantiate(statUIBlockPrefab, statsGrid);
            spawnedStatUIBlock.Setup(tankStatLevels.statType, tankData);
        }
    }
    private void ClearGrid()
    {
        foreach (Transform child in statsGrid)
        {
            Destroy(child.gameObject);
        }
    }
}
