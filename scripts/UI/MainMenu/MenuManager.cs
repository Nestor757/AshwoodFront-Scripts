using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject settingsPanel;
    public Button playButton;
    public Button settingsButton;
    public Button exitButton;
    public Button backButton;

    void Start()
    {
        playButton.onClick.AddListener(PlayGame);
        settingsButton.onClick.AddListener(OpenSettings);
        exitButton.onClick.AddListener(ExitGame);
        backButton.onClick.AddListener(CloseSettings);

        settingsPanel.SetActive(false);
    }

    void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    void ExitGame()
    {
        Application.Quit();

    }
}

