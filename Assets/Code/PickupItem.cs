using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [SerializeField] GameObject interactionUI;

    public bool IsHeld { get; private set; }

    Rigidbody rb;
    BoxCollider boxCollider;
    Transform target;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        boxCollider = GetComponent<BoxCollider>();
        if (interactionUI) interactionUI.SetActive(false);
        target = Camera.main.transform;
    }

    void Update()
    {
        if (interactionUI == null) return;
        interactionUI.transform.rotation = target.rotation;
    }

    public void ShowInteractionUI()
    {
        interactionUI.SetActive(true);
    }

    public void HideInteractionUI()
    {
        interactionUI.SetActive(false);
    }

    public void OnPickedUp(Transform parent)
    {
        IsHeld = true;
        rb.isKinematic = true;
        boxCollider.enabled = false;
        transform.SetParent(parent);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        interactionUI.SetActive(false);
    }
}
