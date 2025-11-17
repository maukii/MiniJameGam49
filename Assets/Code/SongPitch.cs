using UnityEngine;

public class SongPitch : MonoBehaviour
{
    AudioSource audioSource;


    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        audioSource.pitch += Time.deltaTime * 0.001f;
    }
}
