using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Furnace : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject smeltingEffect;
    [SerializeField] private GameObject panelButtons;
    [SerializeField] private List<ResourceSO> possibleFuelList = new List<ResourceSO>();
    [SerializeField] private int oreCapacity;
    [SerializeField] private int fuelCapacity;

    public List<FournaceRecipeSO> recipesList;

    public List<ResourceSO> fuelInFournaceList = new List<ResourceSO>();
    public List<ResourceSO> oreInFournaceList = new List<ResourceSO>();

    private bool isSmelting = false;
    private bool isBurning = false;

    private Inventory inventory;
    private ResourceSO currentFuel;
    private FournaceRecipeSO currentRecipe;

    [SerializeField] private InventoryPickUp inventoryPickUpPrefab;

    private void Awake()
    {
        smeltingEffect.SetActive(false);
        inventory = GameManager.Instance.Inventory;
    }

    private void Update()
    {
        HandleSmelting();
    }

    private bool TryGetFuelSO(out ResourceSO resourceSO)
    {
        foreach (ResourceSO fuel in possibleFuelList)
        {
            if (inventory.GetItemCountBySO(fuel) > 0)
            {
                resourceSO = fuel;
                return true;
            }
        }
        resourceSO = null;
        return false;
    }

    private bool TryGetOreSO(out ResourceSO oreSO)
    {
        foreach (FournaceRecipeSO recipeSO in recipesList)
        {
            if (inventory.GetItemCountBySO(recipeSO.InputResourceSO) > 0)
            {
                oreSO = recipeSO.InputResourceSO;
                return true;
            }
        }
        oreSO = null;
        return false;
    }

    public void AddFuel()
    {
        if (fuelInFournaceList.Count < fuelCapacity)
        {
            if (TryGetFuelSO(out ResourceSO fuelSO))
            {
                inventory.SpendResource(fuelSO, 1);
                fuelInFournaceList.Add(fuelSO);
            }
        }
        else if (fuelInFournaceList.Count >= fuelCapacity)
        {
            Debug.Log("fuel Capacity is full!");
        }
    }

    public void AddOre()
    {
        if (oreInFournaceList.Count > oreCapacity)
        {
            Debug.Log("ore Capacity is full!");
        }
        else
        {
            if (TryGetOreSO(out ResourceSO oreSO))
            {
                oreInFournaceList.Add(oreSO);
                inventory.SpendResource(oreSO, 1);
            }
        }
    }

    public void HandleSmelting()
    {

        if (!isSmelting)
        {
            if (isBurning)
            {
               
                if (oreInFournaceList.Count > 0)
                {
                    ResourceSO ore = oreInFournaceList[0];
                    currentRecipe = FindRecipe(ore);
                    StartCoroutine(SmeltProcess(currentRecipe));
                    oreInFournaceList.RemoveAt(0);
                }
            }
            else
            { 
                if (fuelInFournaceList.Count > 0 && oreInFournaceList.Count > 0)
                {
                    currentFuel = fuelInFournaceList[0];

                    StartCoroutine(Burning(currentFuel.burningTime));
                    fuelInFournaceList.RemoveAt(0);

                }
                else if (fuelInFournaceList.Count <= 0)
                {
                    FinishSmelting();
                   
                }
            }

        }

    }


    public IEnumerator Burning(float burningTime)
    {
        isBurning = true;

        yield return new WaitForSeconds(burningTime);

        isBurning = false;
    }

    private IEnumerator SmeltProcess(FournaceRecipeSO recipe)
    {
        isSmelting = true;
        smeltingEffect.SetActive(true);

        yield return new WaitForSeconds(recipe.smeltingTime);

       Instantiate(inventoryPickUpPrefab, spawnPoint.position, Quaternion.identity).Setup(recipe.OutputSmelterResourceSO);
       
        FinishSmelting();
    }

    private void FinishSmelting()
    {
        isSmelting = false;
        smeltingEffect.SetActive(false);
    }

    private FournaceRecipeSO FindRecipe(ResourceSO ore)
    {
        foreach (FournaceRecipeSO recipe in recipesList)
        {
            if (recipe.InputResourceSO == ore)
            {
                return recipe;
            }
        }
        return null;
    }

    public void ShowButton(bool state)
    {
        panelButtons.SetActive(state);
    }
}