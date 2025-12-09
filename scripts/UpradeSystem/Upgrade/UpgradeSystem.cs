using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeSystem : MonoBehaviour
{
    public static event Action<StatTypeSO>OnStatSelected;
    public static event Action<StatLevel, StatTypeSO>OnStatUpgraded;
    private TankData tankData;
    private StatTypeSO statTypeSO;

    private CoinsHandler coins;
    private StatLevel upgradedStatLevel;

    private void Start()
    {
        coins = GameManager.Instance.Coins;
    }

    public void SelectUpgradeStat(TankData tankData, StatTypeSO statTypeSO)
    {
        this.tankData = tankData;
        this.statTypeSO = statTypeSO;
        print(statTypeSO.statName + " Selected");
        OnStatSelected.Invoke(statTypeSO);
    }

    public bool TryUpgradeStat()
    {
        List<ActiveTankStat> activeTankStats = tankData.GetActiveTankStats();

        ActiveTankStat selectedTankStat = null;
        foreach (ActiveTankStat activeTankStat in activeTankStats)
        {

            selectedTankStat = activeTankStat;

            if (activeTankStat.statTypeSO == statTypeSO)
            {
                int currentStatLevel = selectedTankStat.GetCurrentLevel();

                int nextStatLevel = selectedTankStat.GetNextLevel();

                TankStatLevels levelsSelectedStat = tankData.tankItemSO.tankStatsSO.GetTankStatLevels(activeTankStat.statTypeSO);

                if (currentStatLevel < levelsSelectedStat.statLevels.Count)
                {
                   
                    StatLevel levelToBuy = levelsSelectedStat.statLevels[currentStatLevel];

                    if (coins.GetCoins() >= levelToBuy.statPrice)
                    {
                        coins.SpendCoins(levelToBuy.statPrice);
                        upgradedStatLevel = levelToBuy;

                        activeTankStat.levelNumber++;

                        OnStatUpgraded.Invoke(upgradedStatLevel, statTypeSO);

                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    print("Max Level Reached" + activeTankStat.levelNumber);
                    return false;
                }
            }
        }
        return false;
    }

    private void UpgradeSystem_OnStatSelected(StatTypeSO obj)
    {
        
    }

    private void UpgradeSystem_OnStatUpgraded(StatLevel statLevel, StatTypeSO statTypeSO)
    {
        this.upgradedStatLevel = statLevel;
        this.statTypeSO = statTypeSO;
    }

    public void OnUpgradeButtonPressed()
    {
        if (TryUpgradeStat())
        {
            UpgradeSystem_OnStatUpgraded(upgradedStatLevel, statTypeSO);
            print("Upgrade Successful");
        }
        else
        {
            print("Upgrade Failed");
        }
    }
    
}
