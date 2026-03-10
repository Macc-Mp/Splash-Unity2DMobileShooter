using UnityEngine;
using UnityEngine.UIElements;

public class audioHome : MonoBehaviour
{
    [Header("=================Audio")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;
    public AudioClip background;
    void Start()
    {
        musicSource.clip = background;
        musicSource.loop = true; // Enable looping
        musicSource.Play();
    }

}
