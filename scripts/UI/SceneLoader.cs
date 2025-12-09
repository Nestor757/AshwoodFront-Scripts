using UnityEngine;

public class LoadSceneAction : MonoBehaviour
{
    public void LoadSceneForest()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("LocationForest");
    }

    public void LoadSceneSnowyLands()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SnowyLandsScene");
    }

    public void LoadSceneDunes()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("DunesLocation");
    }

}
