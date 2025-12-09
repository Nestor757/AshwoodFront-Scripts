using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "TankStatsSO", menuName = "")]

public class TankStatsSO : ScriptableObject
{
    public TankItemSO tankItemSO;
    public List<TankStatLevels> statLevels;

    public TankStatLevels GetTankStatLevels(StatTypeSO statType)
    {
        foreach (TankStatLevels tankStatLevels in statLevels)
        {
            if (tankStatLevels.statType == statType)
            {
                return tankStatLevels;
            }
        }
        return null;
    }
}
