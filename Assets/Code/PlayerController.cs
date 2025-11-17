using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 10f;
    [SerializeField] Transform cameraTransform;
    [SerializeField] ParticleSystem runDustParticle;

    PlayerPickup pickup;
    CharacterController controller;
    Animator animator;
    bool dead = false;


    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        pickup = GetComponent<PlayerPickup>();
    }

    void OnEnable()
    {
        Mine.OnMineTriggered += Die;
        EndOfLine.OnLineEndReached += Die;
    }

    void Die()
    {
        dead = true;
        animator.SetTrigger("die");
        pickup.DropAllPickups();
    }

    void OnDisable()
    {
        Mine.OnMineTriggered -= Die;
        EndOfLine.OnLineEndReached -= Die;
    }

    void Update()
    {
        if (dead) return;

        moveSpeed += Time.deltaTime * 0.05f;

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (input != Vector2.zero)
        {
            if (!runDustParticle.isPlaying) runDustParticle.Play();

            Move(input);
        }
        else
        {
            if (runDustParticle.isPlaying) runDustParticle.Stop();
        }

        animator.SetBool("walking", input != Vector2.zero);
    }

    void Move(Vector2 input)
    {
        if (input.sqrMagnitude < 0.01f) return;

        input = input.normalized;

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * input.y + camRight * input.x;
        Vector3 velocity = moveDir * moveSpeed;

        controller.Move(velocity * Time.deltaTime);

        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );
    }
}
