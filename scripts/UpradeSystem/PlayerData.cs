using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PlayerData 
{
    public List<NationTanks> playerNationTanksList;

    public List<NationTanks> GetPlayerTanks()
    {
        return playerNationTanksList;
    }
}
