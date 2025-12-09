using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [field: SerializeField] public Player Player { get; private set; }
    [field: SerializeField] public Canvas InventoryCanvas { get; private set; }
    [field: SerializeField] public Inventory Inventory { get; private set; }
    [field: SerializeField] public GameInput GameInput { get; private set; }
    [field: SerializeField] public PlayerData PlayerData { get; private set; }

    [Header("Upgrade parts")]
    [field: SerializeField] public TankSelectionMenu TankSelectionMenu { get; private set; }
    [field: SerializeField] public TankStats TankStats { get; private set; }
    [field: SerializeField] public UpgradeSystem UpgradeSystem { get; private set; }
    [field: SerializeField] public StatLevel CurrentStatLevel { get; private set; }
    [field: SerializeField] public CoinsHandler Coins { get; private set; }
    [field: SerializeField] public SaveManager SaveManager { get; private set; }


    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than 1 gameManager");
            Destroy(gameObject);
        }
        Instance = this;
    }
}
