using System.Drawing;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private PlayerInput input;
    private Rigidbody rb;
    private Animator animator;


    private Vector3 point;

    private Camera cam;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        input = GetComponent<PlayerInput>();
    }
    private void Start()
    {
        cam = Camera.main;
    }
    private void FixedUpdate()
    {
        Move();

        animator.SetFloat("Move", input.moveh + input.movev);
    }
    private void OnGUI()
    {
        point = new Vector3();
        Event currentEvent = Event.current;
        Vector2 mousePos = new Vector2();

        mousePos.x = currentEvent.mousePosition.x;
        mousePos.y = cam.pixelHeight - currentEvent.mousePosition.y;

        point = cam.ScreenToViewportPoint(new Vector3(mousePos.x, mousePos.y, cam.nearClipPlane));
    }

    private void Move()
    {
        Vector3 moveDistance = input.movev * transform.forward * speed * Time.deltaTime;
        Vector3 moveright = input.moveh * transform.right * speed * Time.deltaTime;
        rb.MovePosition(rb.position + moveDistance + moveright);
        transform.rotation.SetEulerAngles(point.x, point.y, 0);
    }
}
