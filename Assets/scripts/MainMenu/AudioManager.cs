using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [Header("Audio Sources")]
    [SerializeField] AudioSource musicSource;


    [Header("Audio Clips")]
    public AudioClip backgroundMusic;


    private void Start()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }
}
