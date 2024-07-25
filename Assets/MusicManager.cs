using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    private AudioSource MyAudioSource;

    // Indicates if the music is currently playing
    private bool Play;
    // Detect if the button has been clicked
    private bool ToggleChange;

    public Button musicToggleButton; // Reference to the UI Button

    void Start()
    {
        // Fetch the AudioSource from the GameObject
        MyAudioSource = GetComponent<AudioSource>();

        // Ensure the toggle is set to true for the music to play at start-up
        Play = PlayerPrefs.GetInt("IsMusicPlaying", 1) == 1;
        ToggleChange = false;

        // Set the button click event
        if (musicToggleButton != null)
        {
            musicToggleButton.onClick.AddListener(OnMusicToggleButtonClick);
        }

        // Set the initial state of the audio based on PlayerPrefs
        UpdateAudioState();
    }

    void Update()
    {
        // Check if there's been a change in the toggle state
        if (ToggleChange)
        {
            UpdateAudioState();
            ToggleChange = false;
        }
    }

    void OnMusicToggleButtonClick()
    {
        // Toggle the play state
        Play = !Play;
        ToggleChange = true;

        // Save the state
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