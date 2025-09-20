using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip musicClip;

    public void PlayClick()
    {
        musicSource.PlayOneShot(musicClip);
    }
}
