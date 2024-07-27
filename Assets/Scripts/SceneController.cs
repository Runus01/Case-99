using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneController
{
    public static string PreviousScene { get; private set; }

    public static void LoadScene(string sceneName)
    {
        PreviousScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
    }

    public static void LoadPreviousScene()
    {
        if (!string.IsNullOrEmpty(PreviousScene))
        {
            SceneManager.LoadScene(PreviousScene);
        }
        else
        {
            Debug.LogWarning("No previous scene to load.");
        }
    }
}

