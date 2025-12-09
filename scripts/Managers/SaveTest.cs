using UnityEngine;

public class SaveTest : MonoBehaviour
{
    private SaveManager saveManager;

    private void Start()
    {
        saveManager = GameManager.Instance.SaveManager;
        print(saveManager.GetSaver<PlayerDataSaver>());
        
    }
}
