using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Shooting playerShooting;
    private GameInput gameInput;

    private void Start()
    {
        gameInput = GameManager.Instance.GameInput;
        gameInput.OnShoot += GameInput_OnShoot;
    }

    private void GameInput_OnShoot(object sender, System.EventArgs e)
    {
        playerShooting.Shoot();
    }
}
