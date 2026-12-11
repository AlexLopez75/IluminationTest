using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
	[SerializeField] private Animator animator;
	[SerializeField] private PlayerMovement movement;
	[SerializeField] private PlayerDeath death;
	[SerializeField] private float speedSmoothTime = 0.1f;

	private void OnEnable()
	{
		movement.JumpStarted -= OnJumpStarted;
		death.Died += OnDied;
	}

    private void OnDisable()
    {
        movement.JumpStarted -= OnJumpStarted;
		death.Died -= OnDied;
    }

    private void Update()
    {
		animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
		animator.SetFloat("VerticalVelocity", movement.VerticalVelocity);
		animator.SetBool("IsGrounded", movement.IsGrounded);
		animator.SetBool("IsCrouching", movement.IsCrouching);

	}

	private void OnJumpStarted() { animator.SetTrigger("Jump"); }
	private void OnDied() { animator.SetTrigger("Die"); }
}
