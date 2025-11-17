using System;
using UnityEngine;

public class EndOfLine : MonoBehaviour
{
    public static event Action OnLineEndReached;

    [SerializeField] Transform explosionPoint;
    [SerializeField] ParticleSystem furnaceFireParticle;
    [SerializeField] ParticleSystem explosionParticle;
    [SerializeField] AudioSource audioEffect;


    void OnTriggerEnter(Collider other)
    {
        PickupItem item = other.GetComponent<PickupItem>();       
        if (item != null)
        {
            Destroy(item.gameObject);
            OnLineEndReached?.Invoke();

            Instantiate(audioEffect, explosionPoint.position, Quaternion.identity);
            var explosionVFX = Instantiate(explosionParticle, explosionPoint.position, Quaternion.identity);
            Destroy(explosionVFX.gameObject, 2f);

            furnaceFireParticle.Play();
        }
    }
}
