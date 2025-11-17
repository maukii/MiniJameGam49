using System;
using UnityEngine;

public class Mine : MonoBehaviour
{
    public static event Action OnMineTriggered;

    [SerializeField] ParticleSystem explosionEffect;
    [SerializeField] AudioSource audioEffect;


    void OnTriggerEnter(Collider other)
    {      
        if (other.CompareTag("Player"))
        {
            var explosionVFX = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            var audioSFX = Instantiate(audioEffect, transform.position, Quaternion.identity);
            explosionEffect.Play();
            Destroy(explosionVFX.gameObject, 1.5f);
            OnMineTriggered?.Invoke();
            Destroy(gameObject);
        }
    }
}
