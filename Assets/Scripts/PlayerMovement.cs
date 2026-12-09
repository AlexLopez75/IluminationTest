using System;
using UnityEngine;

public class EventSystem : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
	[SerializeField] private float runSpeed = 5f;
	[SerializeField] private float crouchSpeed = 1.2f;
	[SerializeField] private float rotationSpeed = 1.0f;

	[Header("Jump and gravity")]
	[SerializeField] private float jumpHeight = 1.2f;
	[SerializeField] private float gravity = -9.81f;
	[SerializeField] private float jumpDelay = 0.2f;

	[Header("Crouch")]
	[SerializeField] private float crouchHeight = 1.2f;

	[Header("References")]
	[SerializeField] private InputHandler input;
	[SerializeField] private Transform cameraTransform;

	private CharacterController controller;
	private float verticalVelocity;
	private float standingHeight;
	private float jumpTimer = -1f;

	public float CurrentSpeed { get; private set; }
	public bool IsCrouching { get; private set; }
	public bool IsGrounded => controller.isGrounded;
	public float VerticalVelocity => verticalVelocity;

	public event Action JumpStarted;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
		standingHeight = controller.height;
    }

    private void OnEnable()
    {
		input.JumpPressed += OnJumpPressed;
		input.CrouchPressed += OnCrouchPressed;
    }

    private void OnDisable()
	{
		input.JumpPressed -= OnJumpPressed;
		input.CrouchPressed -= OnCrouchPressed;
	}

	private void Update()
	{
		UpdateLanding();
		//Vector3 movementDirection = IsLanding
	}


    private void OnJumpPressed()
	{
		throw new NotImplementedException();
	}

	private void OnCrouchPressed()
	{
		throw new NotImplementedException();
	}

	private Vector3 GetMoveDierction() 
	{
		Vector2 inputValue = input.MoveInput;

		Vector3 forward = cameraTransform.forward;
		forward.y = 0f;
		forward.Normalize();
		Vector3 right = cameraTransform.right;
		right.y = 0f;
		right.Normalize();

		Vector3 direction = forward * inputValue.y + right * inputValue.x;
		return Vector3.ClampMagnitude(direction, 1f);
	}

	public void RotateTowards(Vector3 direction)
	{
		if (direction == Vector3.zero) { return; }

		Quaternion targetRotation = Quaternion.LookRotation(direction);
		transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
	}

	private void UpdateJumpPreparation() 
	{
		if (jumpTimer < 0f)
		{
			return;
		}

		jumpTimer -= Time.deltaTime;

		if (jumpTimer < 0f)
		{
			verticalVelocity = Mathf.Sqrt(jumpHeight * -2 * gravity);
		}
	}

	    private void UpdateLanding()
    {
        throw new NotImplementedException();
    }


}
