using UnityEngine;
using System.Collections;

public class BackgroundMusicPlayer : MonoBehaviour
{
    public AudioClip[] musicTracks;          // Drag music clips into this in Inspector
    public float fadeDuration = 1f;          // Duration of fade in/out

    private AudioSource audioSource;
    private int currentTrack = 0;
    private bool isFading = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (musicTracks.Length > 0)
        {
            StartCoroutine(FadeInTrack(musicTracks[currentTrack]));
        }
    }

    void Update()
    {
        if (GameManager.Instance.isMuted)
        {
            // If muted, immediately stop sound and set volume 0
            if (audioSource.volume > 0 || audioSource.isPlaying)
            {
                audioSource.volume = 0;
                audioSource.Stop();
            }
            return;
        }

        if (!audioSource.isPlaying && !isFading)
        {
            currentTrack = (currentTrack + 1) % musicTracks.Length;
            StartCoroutine(FadeInTrack(musicTracks[currentTrack]));
        }

        // Optionally, smoothly restore volume if muted was turned off mid-play
        if (audioSource.volume < 1f && !isFading)
        {
            audioSource.volume = Mathf.Lerp(audioSource.volume, 1f, Time.deltaTime * 2f);
        }
    }


    IEnumerator FadeInTrack(AudioClip newClip)
    {
        isFading = true;

        // Optional: Fade out current audio if it's playing
        if (audioSource.isPlaying)
        {
            yield return StartCoroutine(FadeOut());
        }

        if (GameManager.Instance.isMuted)
        {
            // If muted, don't start playing new track
            isFading = false;
            yield break;
        }

        // Switch to new track
        audioSource.clip = newClip;
        audioSource.volume = 0f;
        audioSource.Play();

        // Fade in
        float time = 0f;
        while (time < fadeDuration)
        {
            if (GameManager.Instance.isMuted)
            {
                audioSource.volume = 0f;
                audioSource.Stop();
                isFading = false;
                yield break;
            }

            audioSource.volume = Mathf.Lerp(0f, 1f, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        audioSource.volume = 1f;
        isFading = false;
    }

    IEnumerator FadeOut()
    {
        float startVolume = audioSource.volume;
        float time = 0f;

        while (time < fadeDuration)
        {
            if (GameManager.Instance.isMuted)
            {
                audioSource.volume = 0f;
                audioSource.Stop();
                yield break;
            }

            audioSource.volume = Mathf.Lerp(startVolume, 0f, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = 0f;
    }
}
