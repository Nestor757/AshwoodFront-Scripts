using UnityEngine;

[CreateAssetMenu]

public class ResourceSO : ScriptableObject
{
    public string name;
    public Sprite icon;
    public int maxCount;
    public GameObject model;
    public float burningTime;
}
