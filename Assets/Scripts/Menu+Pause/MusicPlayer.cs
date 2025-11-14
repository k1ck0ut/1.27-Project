using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip musicClip;
    public float volume = 0.5f;

    private AudioSource musicSource;

    private const string VolumeKey = "MusicVolume";

    void Start()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = musicClip;
        musicSource.loop = true;
        volume = PlayerPrefs.GetFloat(VolumeKey, volume);
        musicSource.volume = volume;

        musicSource.Play();
    }

    public void SetVolume(float newVolume)
    {
        volume = newVolume;
        if (musicSource != null)
            musicSource.volume = volume;

        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }
}
