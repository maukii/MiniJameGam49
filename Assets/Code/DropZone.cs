using System;
using UnityEngine;

public class DropZone : MonoBehaviour
{
    public static event Action OnItemDropped;

    [SerializeField] Transform dropPoint;
    [SerializeField] GameObject itemPrefab;
    [SerializeField] AudioSource dropAudioSource;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.TryGetComponent<PlayerPickup>(out var playerPickup);
            if (playerPickup != null)
            {
                if (playerPickup.HeldItem == null) return;

                playerPickup.DropZoneReached();
                DropItem();
                OnItemDropped?.Invoke();
            }
        }
    }

    void DropItem()
    {
        var dropItem = Instantiate(itemPrefab, dropPoint.position, UnityEngine.Random.rotation);
        Instantiate(dropAudioSource, dropPoint.position, Quaternion.identity);
        Destroy(dropItem.gameObject, 3f);
    }
}
