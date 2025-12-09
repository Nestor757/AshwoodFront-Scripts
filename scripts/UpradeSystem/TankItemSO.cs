using UnityEngine;

[CreateAssetMenu(fileName = "TankItemSO", menuName = "Tanks")]
public class TankItemSO : ScriptableObject
{
    public int price;
    public TankStatsSO tankStatsSO;

    public Sprite icon;
    public string nameTank;
    public GameObject prefab;
    
}
