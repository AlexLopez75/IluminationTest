using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool SprintHeld { get; private set; }

	public InputAction moveAction;
	public InputAction sprintAction;
	public InputAction jumpAction;
	public InputAction crouchAction;
	public InputAction dieAction;

	public event Action JumpPressed;
	public event Action CrouchPressed;
	public event Action DiePressed;

    private void Awake()
    {
		moveAction = InputSystem.actions.FindAction("Move");
		sprintAction = InputSystem.actions.FindAction("Sprint");
        jumpAction = InputSystem.actions.FindAction("Jump");
		crouchAction = InputSystem.actions.FindAction("Crouch");
		dieAction = InputSystem.actions.FindAction("Die");
    }

	private void OnEnable()
	{
		moveAction.performed += OnMove;
		moveAction.canceled += OnMove;
		sprintAction.performed += OnSprint;
		sprintAction.canceled += OnSprint;
		jumpAction.performed += OnJump;
		crouchAction.performed += OnCrouch;
		dieAction.performed += OnDie;
	}

	private void OnDisable()
	{
		moveAction.performed -= OnMove;
		moveAction.canceled -= OnMove;
		sprintAction.performed -= OnSprint;
		sprintAction.canceled -= OnSprint;
		jumpAction.performed -= OnJump;
		crouchAction.performed -= OnCrouch;
		dieAction.performed -= OnDie;
	}

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnMove(InputAction.CallbackContext context)
	{
		MoveInput = context.ReadValue<Vector2>();
	}

	private void OnSprint(InputAction.CallbackContext context)
	{
		SprintHeld = context.ReadValueAsButton();
	}

	private void OnJump(InputAction.CallbackContext context)
	{
		JumpPressed?.Invoke();
	}

	private void OnCrouch(InputAction.CallbackContext context)
	{
		CrouchPressed?.Invoke();
	}

	private void OnDie(InputAction.CallbackContext context)
	{
		DiePressed?.Invoke();
	}
}
