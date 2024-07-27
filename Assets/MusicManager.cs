using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    private AudioSource MyAudioSource;

    private bool Play; //music playing
    private bool ToggleChange;

    public Button musicToggleButton; 

    void Start()
    {
        MyAudioSource = GetComponent<AudioSource>();

        Play = PlayerPrefs.GetInt("IsMusicPlaying", 1) == 1;
        ToggleChange = false;

        if (musicToggleButton != null)
        {
            musicToggleButton.onClick.AddListener(OnMusicToggleButtonClick);
        }

        UpdateAudioState();
    }

    void Update()
    {
        if (ToggleChange)
        {
            UpdateAudioState();
            ToggleChange = false;
        }
    }

    void OnMusicToggleButtonClick()
    {
        Play = !Play;
        ToggleChange = true;

        // Save the state to apply to every scene :)
        PlayerPrefs.SetInt("IsMusicPlaying", Play ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void UpdateAudioState()
    {
        if (Play)
        {
            if (!MyAudioSource.isPlaying)
            {
                MyAudioSource.Play();
            }
        }
        else
        {
            if (MyAudioSource.isPlaying)
            {
                MyAudioSource.Stop();
            }
        }
    }
}