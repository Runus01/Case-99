using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ButtonScript : MonoBehaviour
{
    // Called when we click the "New Game" button.
    public void OnNewGameButton ()
    {
        SceneManager.LoadScene(1);
    }

    // Called when we click the "Load Game" button.
    public void OnLoadGameButton ()
    {
        SceneManager.LoadScene(2);
    }

    // Called when we click the "Settings" button.
    public void OnSettingsButton ()
    {
        SceneManager.LoadScene(3);
    }

    // Called when we click the "Quit" button.
    public void OnQuitButton ()
    {
        Application.Quit();
    }
}
