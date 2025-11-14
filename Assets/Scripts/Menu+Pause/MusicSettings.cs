using UnityEngine;
using UnityEngine.UI;

public class MusicSettings : MonoBehaviour
{
    public Slider volumeSlider;
    private MusicPlayer musicPlayer;

    void Start()
    {
        musicPlayer = FindFirstObjectByType<MusicPlayer>();

        if (volumeSlider != null && musicPlayer != null)
        {
            volumeSlider.value = musicPlayer.volume;
            volumeSlider.onValueChanged.AddListener(UpdateVolume);
        }
    }

    void UpdateVolume(float value)
    {
        if (musicPlayer != null)
        {
            musicPlayer.SetVolume(value);
        }
    }
}
