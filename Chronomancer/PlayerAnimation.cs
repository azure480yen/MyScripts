using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;
    private PlayerInput input;
    private CharacterController controller;


    void Start()
    {
        input = GetComponent<PlayerInput>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float realSpeed = controller.velocity.magnitude;
        animator.SetFloat("Speed", realSpeed );
        animator.SetBool("IsDashing", input.Dash);
        animator.SetBool("IsCrouching", input.Crouch);
        animator.SetBool("IsGrounded", controller.isGrounded);
        animator.SetBool("Fall", PlayerInput.IsFalling);
        if (input.Jump)
        {
            animator.SetTrigger("Jump");
        }

    }
}
