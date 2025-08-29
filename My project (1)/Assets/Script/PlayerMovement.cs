using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private PlayerInput input;
    private Rigidbody rb;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        input = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        Move();

        animator.SetFloat("Move", input.moveh + input.movev);
    }

    private void Move()
    {
        Vector3 moveDistance = input.movev * transform.forward * speed * Time.deltaTime;
        Vector3 moveright = input.moveh * transform.right * speed * Time.deltaTime;
        rb.MovePosition(rb.position + moveDistance + moveright);
    }
}
