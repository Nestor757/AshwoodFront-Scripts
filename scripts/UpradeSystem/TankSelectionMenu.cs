using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class TankSelectionMenu : MonoBehaviour
{
    [SerializeField] private Transform mainGrid;
    [SerializeField] private NationVisual nationVisualPrefab;
    [SerializeField] private TankSelectionVisual tankVisualPrefab;
    [SerializeField] private TankInfoUI tankInfoUI;

    private TankData selectedTank;
    private bool isTankInfoActive;
    private GameInput gameInput;

    private void Start()
    {
        SpawnNations();
        gameInput = GameManager.Instance.GameInput;
        gameInput.OnExitUI += GameInput_OnExitUI;
    }

    private void GameInput_OnExitUI(object sender, EventArgs e)
    {
        if (isTankInfoActive == false && gameObject.activeInHierarchy == true)
        {
            gameObject.SetActive(false);
        }
        else if (isTankInfoActive && gameObject.activeInHierarchy)
        {
            HideSelectedTankInfo();
        }
        
    }

    public void SelectTank(TankData newTankData)
    {
        selectedTank = newTankData;

        if (selectedTank == null)
        {
            Debug.LogError("Selected tank is null");
            return;
        }

        tankInfoUI.Setup(selectedTank);
        ShowSelectedTankInfo();
    }

    private void HideSelectedTankInfo()
    {
        tankInfoUI.gameObject.SetActive(false);
        isTankInfoActive = false;
    }

    private void ShowSelectedTankInfo()
    {
        tankInfoUI.gameObject.SetActive(true);
        isTankInfoActive = true;
    }

    private void SpawnNations()
    {
        List<NationTanks> nationsTanksList = GameManager.Instance.PlayerData.GetPlayerTanks();

        foreach (NationTanks nationTank in nationsTanksList)
        {
            NationVisual spawnedNationVisual = Instantiate(nationVisualPrefab, mainGrid);
            spawnedNationVisual.Setup(nationTank.nationIcon);

            foreach (TankItemSO tankItemSO in nationTank.nationTanksList)
            {
                TankSelectionVisual spawnedTankSelectionVisual = Instantiate(tankVisualPrefab, spawnedNationVisual.GetTankGrid());
                spawnedTankSelectionVisual.GetComponent<TankData>().Setup(tankItemSO);
            }
        }
    }
}
