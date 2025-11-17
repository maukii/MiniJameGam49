using UnityEngine;

public class StepAudioHandler : MonoBehaviour
{
    [SerializeField] AudioSource stepAudioSource;


    public void PlayStepAudio()
    {
        stepAudioSource.Play();
    }
}
