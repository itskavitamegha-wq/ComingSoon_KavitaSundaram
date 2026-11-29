using UnityEngine;
using System.Collections;

public class RoomMusicTrigger : MonoBehaviour
{
    public AudioSource audioSource;
    public float fadeDuration = 2f;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(FadeIn());
        }
    }

    IEnumerator FadeIn()
    {
        float targetVolume = audioSource.volume;

        audioSource.volume = 0;
        audioSource.Play();

        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            audioSource.volume = Mathf.Lerp(
                0f,
                targetVolume,
                t / fadeDuration
            );

            yield return null;
        }

        audioSource.volume = targetVolume;
    }
}