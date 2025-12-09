using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public event EventHandler OnInteract;
    public event EventHandler OnSecondInteract;
    public event EventHandler OnShoot;

    public event EventHandler OnExitUI;
    public event EventHandler OnOpeningInventory;

    private InputActions inputActions;

    private void Awake()
    {
        inputActions = new InputActions();
        inputActions.Player.Enable();
        inputActions.UI.Enable();

        inputActions.Player.Interact.performed += Interact_performed;
        inputActions.Player.SecondInteract.performed += SecondInteract_performed;
        inputActions.Player.Attack.performed += Attack_performed;

        inputActions.UI.Exit.performed += Exit_performed;
        inputActions.UI.OpenInventory.performed += OpenInventory_performed;

    }

    

    private void OpenInventory_performed(InputAction.CallbackContext obj)
    {
        OnOpeningInventory(this, EventArgs.Empty);
    }

    public void Exit_performed(InputAction.CallbackContext obj)
    {
        OnExitUI(this, EventArgs.Empty);
    }

    private void Attack_performed(InputAction.CallbackContext obj)
    {
        OnShoot(this, EventArgs.Empty);
    }

    private void SecondInteract_performed(InputAction.CallbackContext obj)
    {
        OnSecondInteract(this, EventArgs.Empty);
    }

    private void Interact_performed(InputAction.CallbackContext obj)
    {
        OnInteract(this, EventArgs.Empty);
    }
}
