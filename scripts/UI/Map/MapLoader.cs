using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapLoader : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            SceneManager.LoadScene("MapScene");
        }
    }
    public void LoadMap()
    {
        SceneManager.LoadScene("MapScene");
    }

   
}
