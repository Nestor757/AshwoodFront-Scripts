using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class TankSelectionLocking : MonoBehaviour
{
    [SerializeField] private Image blockImage;
    [SerializeField] private TankSelectionVisual tankVisual;

    private TankData tankData;
   

    private void Start()
    {
       tankData = tankVisual.GetTankItemSO();
    }

    private void Update()
    {
       IsTankPurchased();
    }

    private void IsTankPurchased()
    {
        if (tankData.isPurchased == false)
        {
            blockImage.gameObject.SetActive(true);
        }
        else
        {
            blockImage.gameObject.SetActive(false);
        }
    }
}
