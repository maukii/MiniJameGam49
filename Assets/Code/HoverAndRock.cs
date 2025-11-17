using UnityEngine;

public class HoverAndRock : MonoBehaviour
{
    [SerializeField] bool z = false;
    [SerializeField] float hoverAmplitude = 0.25f;
    [SerializeField] float hoverSpeed = 1.5f;

    [SerializeField] float rockAngle = 15f;
    [SerializeField] float rockSpeed = 1f;

    float _baseY;


    void Awake() => _baseY = transform.localPosition.y;

    void Update()
    {
        float t = Time.time;

        float hoverOffset = Mathf.Sin(t * hoverSpeed) * hoverAmplitude;
        Vector3 pos = transform.localPosition;
        pos.y = _baseY + hoverOffset;
        transform.localPosition = pos;

        float rot = Mathf.Sin(t * rockSpeed) * rockAngle;
        Quaternion rotX = Quaternion.Euler(rot, 0f, 0f);
        Quaternion rotZ = Quaternion.Euler(0f, 0f, rot);

        if (z)
            transform.localRotation = rotZ;
        else
            transform.localRotation = rotX;
    }
}
