using System;
using UnityEngine;

public class InventoryPickUp : MonoBehaviour, IInteractable
{
    public event EventHandler OnPlayerPickedObject;

    [SerializeField] private ResourceSO resourceSO;
    [SerializeField] private GameObject uiButton;
    
    private void Start()
    {
        GameObject spawnedModel =  Instantiate(resourceSO.model, transform);
        spawnedModel.transform.localPosition = Vector3.zero;
    }


    public void Interact()
    {
        bool canAdd = GameManager.Instance.Inventory.TryAddItemToInventory(resourceSO, 1);
        if (canAdd)
        {
            OnPlayerPickedObject?.Invoke(this, EventArgs.Empty);
            Destroy(gameObject);
        }
    }

    public ResourceSO GetPickUpItemResourceSO()
    {
        return resourceSO;
    }

    public void Setup(ResourceSO newResourceSO)
    {
        resourceSO = newResourceSO;
    }
}
