using UnityEngine;

public class audioManager : MonoBehaviour
{
    public static audioManager instance;

    [Header("Audio clip")]
    public AudioClip fireClip;
    public AudioClip hitClip;
    public AudioClip lossClip;
    public AudioClip winClip;

    public AudioSource musicSource;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        musicSource = GetComponent<AudioSource>();
    }
    public void PlayFire()
    {
        musicSource.PlayOneShot(fireClip);
    }
    public void PlayHit()
    {
        musicSource.PlayOneShot(hitClip);
    }
    public void PlayLoss()
    {
        musicSource.PlayOneShot(lossClip);
    }
    public void PlayWin()
    {
        musicSource.PlayOneShot(winClip);
    }
}
