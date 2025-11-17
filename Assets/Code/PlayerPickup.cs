using System;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    [SerializeField] float pickupRadius = 1.2f;
    [SerializeField] float pickupRange = 0.8f;
    [SerializeField] LayerMask pickupMask;
    [SerializeField] Transform holdPoint;

    public PickupItem HeldItem => heldItem;
    PickupItem currentHoveredItem;
    PickupItem heldItem;
    Animator anim;


    void Awake() => anim = GetComponentInChildren<Animator>();

    void Update()
    {
        CheckForPickup();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldItem == null) TryPickup();
        }

        anim.SetBool("holding", heldItem != null);
    }

    void CheckForPickup()
    {
        if (heldItem != null)
        {
            if (currentHoveredItem != null)
            {
                currentHoveredItem.HideInteractionUI();
                currentHoveredItem = null;
            }
            return;
        }

        Vector3 origin = transform.position + transform.forward * pickupRange;
        Collider[] hits = Physics.OverlapSphere(origin, pickupRadius, pickupMask);

        PickupItem nearest = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<PickupItem>(out PickupItem item) && !item.IsHeld)
            {
                float d = (item.transform.position - transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    nearest = item;
                }
            }
        }

        if (nearest == null)
        {
            if (currentHoveredItem != null)
            {
                currentHoveredItem.HideInteractionUI();
                currentHoveredItem = null;
            }
            return;
        }

        if (nearest != currentHoveredItem)
        {
            if (currentHoveredItem != null)
                currentHoveredItem.HideInteractionUI();

            currentHoveredItem = nearest;
            currentHoveredItem.ShowInteractionUI();
        }
    }

    void TryPickup()
    {
        Vector3 origin = transform.position + transform.forward * pickupRange;
        Collider[] hits = Physics.OverlapSphere(origin, pickupRadius, pickupMask);

        if (hits.Length == 0) return;

        PickupItem item = null;
        float closest = Mathf.Infinity;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<PickupItem>(out PickupItem candidate) && !candidate.IsHeld)
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closest)
                {
                    closest = dist;
                    item = candidate;
                }
            }
        }

        if (item == null) return;

        heldItem = item;
        heldItem.OnPickedUp(holdPoint);
    }

    public void DropZoneReached()
    {
        if (heldItem == null) return;

        Destroy(heldItem.gameObject);
        heldItem = null;
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + transform.forward * pickupRange;
        Gizmos.DrawWireSphere(origin, pickupRadius);
    }

    public void DropAllPickups()
    {
        if (heldItem != null)
        {
            Destroy(heldItem.gameObject);
            heldItem = null;
        }
    }
}
