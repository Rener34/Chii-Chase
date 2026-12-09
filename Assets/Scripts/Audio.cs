using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SceneMusic : MonoBehaviour
{
    [Header("Background Music")]
    public AudioClip musicClip;
    [Range(0f, 1f)]
    public float volume = 0.5f;
    public bool loopMusic = true;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = musicClip;
        audioSource.volume = volume;
        audioSource.loop = loopMusic;
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        if (audioSource.clip != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}