using System.Collections.Generic;
using UnityEngine;

public class DropOnDeath : MonoBehaviour
{
    public List<GameObject> dropPrefabs = new List<GameObject>();
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private int minCount;
    [SerializeField] private int maxCount;

   
    public void Drop()
    {
        foreach (GameObject dropPrefab in dropPrefabs)
        {
            int count = Random.Range(minCount, maxCount + 1);

            for (int i = 0; i < count; i++)
            {
                Transform point = spawnPoint != null ? spawnPoint : transform;

                Vector3 randomOffset = new Vector3(
                Random.Range(-2f, 2f),
                0f,
                Random.Range(-2f, 2f)
                );
                Vector3 spawnPos = point.position + randomOffset;

                Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(20f, 45f), 20f);

                Instantiate(dropPrefab, spawnPos, randomRotation);
            }
        }
            
        
    }

    
}
