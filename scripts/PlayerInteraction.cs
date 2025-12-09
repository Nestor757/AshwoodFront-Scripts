using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private List<IInteractable> interactionObjects = new List<IInteractable>();
    private GameInput gameInput;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IInteractable interactable))
        {
            interactionObjects.Add(interactable);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out IInteractable interactable) )
        {
            interactionObjects.Remove(interactable);
        }
    }

    private void Start()
    {
        gameInput = GameManager.Instance.GameInput;
        gameInput.OnInteract += GameInput_OnInteract;
        gameInput.OnSecondInteract += GameInput_OnSecondInteract;
    }

    private void GameInput_OnSecondInteract(object sender, System.EventArgs e)
    {
        foreach (InventoryPickUp interactable in interactionObjects.ToList())
        {
            interactable.Interact();
            interactionObjects.Remove(interactable);
        }
    }

    private void GameInput_OnInteract(object sender, System.EventArgs e)
    {  
        if (interactionObjects.Count <= 0)
        {

        }
        else
        {
            interactionObjects[0].Interact();
            interactionObjects.RemoveAt(0);
        }
    }
}
