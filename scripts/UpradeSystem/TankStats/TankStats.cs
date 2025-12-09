using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TankStats", menuName = "")]
public class TankStats : ScriptableObject
{
    public StatTypeSO health;
    public StatTypeSO armor;
    public StatTypeSO maneurity;
    public StatTypeSO speed;
    public StatTypeSO damage;

    public List<StatTypeSO> GetAllStats()
    {
        return new List<StatTypeSO> { health, armor, maneurity, speed, damage };
    }
}
