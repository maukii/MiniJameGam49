using UnityEngine;

public class Convayer : MonoBehaviour
{
    [SerializeField] float speed = 2f;

    Rigidbody rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 pos = rb.position;
        rb.position += Vector3.right * speed * Time.fixedDeltaTime;
        rb.MovePosition(pos);
    }
}
