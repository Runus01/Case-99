using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    // Called when we click the "New Game" button.
    public void OnNewGameButton()
    {
       // StartCoroutine(LoadSceneAfterDelay("1", 0.2f));
        SceneManager.LoadScene(1);
    }

    // Called when we click the "Load Game" button.
    public void OnLoadGameButton()
    {
        SceneManager.LoadScene("LoadGameScene");
    }

    // Called when we click the "Settings" button.
    public void OnSettingsButton()
    {
        SceneManager.LoadScene("SettingsScene");
    }

    // Called when we click the "Quit" button.
    public void OnQuitButton()
    {
        Application.Quit();
    }
}

