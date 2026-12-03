using UnityEngine;

public class Musique : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private AudioClip clipVictoire;

    /// <summary>
    /// Change la musique pour celle de victoire.
    /// </summary>
    public void victoire()
    {
        audioSource.Stop();
        audioSource.clip = clipVictoire;
        audioSource.Play();
    }
}
