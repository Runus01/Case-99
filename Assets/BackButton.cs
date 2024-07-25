using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackButton : MonoBehaviour
{
    public Button backButton; // Reference to the UI Button

    void Start()
    {
        // Ensure the backButton is assigned in the Inspector
        if (backButton == null)
        {
            Debug.LogError("BackButton not assigned. Please assign it in the Inspector.");
            return;
        }

        // Add listener to the button click event
        backButton.onClick.AddListener(OnBackButtonClick);
    }

    void OnBackButtonClick()
    {
        // Load the menu scene
        SceneManager.LoadScene("Menu");
    }
}
