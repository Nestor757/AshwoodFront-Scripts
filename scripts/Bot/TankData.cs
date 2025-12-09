using System.Collections.Generic;
using UnityEngine;

public class TankData : MonoBehaviour
{
    private List<ActiveTankStat> activeTankStatsList = new List<ActiveTankStat>();
    [field: SerializeField] public TankItemSO tankItemSO { get; private set; }

    public bool isPurchased;

    private TankStats tankStats;

    private void Awake()
    {
        tankStats = GameManager.Instance.TankStats;
    }

    private void Start()
    {
        ConfigureActiveTankStats();
    }

    public void Setup(TankItemSO newTankSO)
    {
        tankItemSO = newTankSO;
        
    }

    public void ConfigureActiveTankStats()
    {
        List<StatTypeSO> statTypesList = tankStats.GetAllStats();

        foreach (StatTypeSO statType in statTypesList)
        {
            activeTankStatsList.Add(new ActiveTankStat(statType));
        }

        foreach (ActiveTankStat activeTankStat in activeTankStatsList)
        {
            activeTankStat.levelNumber = 1;
        }
    }

    public List<ActiveTankStat> GetActiveTankStats()
    {
        return activeTankStatsList;
    }
}



[System.Serializable]
public class NationTanks
{
    public string nationName;
    public Sprite nationIcon;
    public List<TankItemSO> nationTanksList;
}

public class ActiveTankStat
{
    public int levelNumber;
    public StatTypeSO statTypeSO;

    public ActiveTankStat(StatTypeSO statTypeSO)
    {
        this.statTypeSO = statTypeSO;
    }

    public int GetCurrentLevel()
    {
        return levelNumber;
    }

    public int GetNextLevel()
    {
        return levelNumber +1 ;
    }
}


