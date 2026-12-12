using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float dashSpeed = 10f;
    [SerializeField] float crouchSpeed = 2.5f;
    [SerializeField] float jumpSpeed = 8f;
    [SerializeField] float rotateSpeed = 10f;

    private CharacterController controller;
    private PlayerInput input;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInput>();
    }

    void Update()
    {

        if (PlayerInput.IsLooting)
        {
            controller.Move(Vector3.zero);
            return;
        }

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;
        camForward.y = 0;
        camRight.y = 0;

        Vector3 moveDir = (camForward * input.MoveAxis.y + camRight * input.MoveAxis.x).normalized;

        float speed = moveSpeed;
        if (input.Crouch)
        {
            speed = crouchSpeed;
        }
        else if (input.Dash)
        {
            speed = dashSpeed;
        }
        Vector3 horizontal = moveDir * speed;

        if (controller.isGrounded)
        {
            velocity.y = -1f;
            if (input.Jump && !input.Crouch)
                velocity.y = jumpSpeed;
        }
        else
        {

            velocity.y += Physics.gravity.y * Time.deltaTime;
        }

        controller.Move(new Vector3(horizontal.x, velocity.y, horizontal.z) * Time.deltaTime);

        if (input.MoveAxis.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }
        if (velocity.y < -1.5f)
        {
            PlayerInput.IsFalling = true;
        }
        else
        {
            PlayerInput.IsFalling = false;
        }
    }
}
