using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatUIBlock : MonoBehaviour
{
    [field: SerializeField] public TextMeshProUGUI valueText { get; private set; }
    [field: SerializeField] public TextMeshProUGUI priceText { get; private set; }
    [field: SerializeField] public TextMeshProUGUI levelNumberText { get; private set; }
    [field: SerializeField] public TextMeshProUGUI statName { get; private set; }
    [field: SerializeField] public Image statIcon { get; private set; }

    [SerializeField] private GameObject selectVisual;
    [SerializeField] private Button button;

    private StatTypeSO statTypeSO;
    private TankData tankData;
    
    public void Setup(StatTypeSO statTypeSO, TankData tankData)
    {
        this.statTypeSO = statTypeSO;
        this.tankData = tankData;

        statName.text = statTypeSO.statName;
        statIcon.sprite = statTypeSO.statIcon;
        
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => GameManager.Instance.UpgradeSystem.SelectUpgradeStat(tankData, statTypeSO));
        
        UpgradeSystem.OnStatSelected -= UpgradeSystem_OnStatSelected;
        UpgradeSystem.OnStatUpgraded -= UpgradeSystem_OnStatUpgraded;
        UpgradeSystem.OnStatSelected += UpgradeSystem_OnStatSelected;
        UpgradeSystem.OnStatUpgraded += UpgradeSystem_OnStatUpgraded;

        Refresh();
    }

    private void UpgradeSystem_OnStatUpgraded(StatLevel currentStatLevel, StatTypeSO statTypeSO)
    {
        if (statTypeSO == this.statTypeSO)
        {
            Refresh();
        }
    }

    private void UpgradeSystem_OnStatSelected(StatTypeSO selectedStatType)
    {
        if (selectVisual != null)
            selectVisual.SetActive(selectedStatType == statTypeSO);
    }


    public void Refresh()
    {
        List<ActiveTankStat> activeTankStats = tankData.GetActiveTankStats();
        var active = activeTankStats.FirstOrDefault(a => a.statTypeSO == statTypeSO);

        // Get levels data from TankItemSO
        var levelsWrapper = tankData.tankItemSO?.tankStatsSO?.GetTankStatLevels(statTypeSO);
        StatLevel displayLevel = null;

        if (levelsWrapper != null && levelsWrapper.statLevels != null && levelsWrapper.statLevels.Count > 0)
        {
            int idx = Mathf.Clamp(active.GetCurrentLevel() - 1, 0, levelsWrapper.statLevels.Count - 1);
            displayLevel = levelsWrapper.statLevels[idx];
        }

        // Fallback to using incoming or default values if no levels data
        if (displayLevel != null)
        {
            levelNumberText.text = "Level:" + active.GetCurrentLevel().ToString();
            priceText.text = displayLevel.statPrice.ToString();
            valueText.text = displayLevel.statValue.ToString();
        }
        else
        {
            levelNumberText.text = "Level:" + active.GetCurrentLevel().ToString();
            priceText.text = "-";
            valueText.text = "-";
        }
    }

    private void OnDestroy()
    {
        UpgradeSystem.OnStatSelected -= UpgradeSystem_OnStatSelected;
        UpgradeSystem.OnStatUpgraded -= UpgradeSystem_OnStatUpgraded;
        if (button != null) button.onClick.RemoveAllListeners();
    }

}
