using UnityEngine;

[CreateAssetMenu(fileName = "NewSmeltableRecipeSO", menuName = "SmeltableRecipeSO")]

public class FournaceRecipeSO : ScriptableObject
{
    public ResourceSO InputResourceSO;
    public ResourceSO OutputSmelterResourceSO;
    public float smeltingTime;
}
