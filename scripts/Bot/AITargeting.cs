using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class AITargeting : MonoBehaviour
{
    public event Action<Transform> OnTargetFound;
    public event Action OnTargetLost;

    private List<Transform> targets = new List<Transform>();

    private void OnTriggerEnter(Collider other)
    {     
        if (other.TryGetComponent(out Player player))// скрипт союзників
        {
            targets.Add(player.transform);
            OnTargetFound?.Invoke(player.transform);
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Player player))// скрипт союзників?
        {
            if (targets.Contains(player.transform))
            {
               targets.Remove(player.transform);
                if (targets.Count == 0)
                {
                    OnTargetLost?.Invoke();
                }
            }
        }
    }

   
}
