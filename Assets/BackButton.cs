using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackButton : MonoBehaviour
{
    public Button backButton;

    public Button backToGameButton;

    private static string previousScene;

    void Start()
    {
        if (backButton == null)
        {
            Debug.LogError("BackButton not assigned. Please assign it in the Inspector.");
            return;
        }

        backButton.onClick.AddListener(OnBackButtonClick);

        if (backToGameButton != null)
        {
            backToGameButton.onClick.AddListener(OnBackToGameButtonClick);
        }

        // Store the current scene as the last scene if it's not the settings scene
        if (SceneManager.GetActiveScene().name != "SettingsScene")
        {
            PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);
        }
    }

    void OnBackButtonClick()
    {
        SceneManager.LoadScene("Menu");
    }

    void OnBackToGameButtonClick()
    {
        SceneController.LoadPreviousScene();
    }
}

