using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private OrbitalCamera orbitalCamera;

	// Input System
	private PlayerInputs _inputs = null;
	private InputAction _jumpAction = null;
	private InputAction _lookAction = null;
	private InputAction _moveAction = null;
	private InputAction _sprintAction = null;
	private InputAction _zoomAction = null;

	// components
	private PlayerMovement _playerMovement;

	protected void Awake()
	{
		_inputs = new PlayerInputs();

		if (_inputs == null)
			Debug.LogError("Failed to construct PlayerInputs instance.");

		_playerMovement = GetComponent<PlayerMovement>();

		if (orbitalCamera == null)
			Debug.LogError("Orbital Camera is null");
	}

	protected void Start()
	{
		_jumpAction = _inputs.Player.Jump;
		_lookAction = _inputs.Player.Look;
		_moveAction = _inputs.Player.Move;
		_sprintAction = _inputs.Player.Sprint;
		_zoomAction = _inputs.Player.Zoom;

		Cursor.lockState =  CursorLockMode.Locked;

		orbitalCamera.SetTarget(transform);
	}

	protected void OnEnable()
	{
		_inputs.Player.Enable();
	}

	protected void OnDisable()
	{
		_inputs.Player.Disable();
	}

	protected void Update()
	{
		HandleOrbitalCamera();
		HandleMovement();
	}

	private void HandleMovement()
	{
		Vector2 input = _moveAction.ReadValue<Vector2>();
		bool isSprinting = _sprintAction.IsPressed();

		_playerMovement.MoveFromOrbital(input, orbitalCamera, isSprinting);
	}

	private void HandleOrbitalCamera()
	{
		Vector2 look = _lookAction.ReadValue<Vector2>();
		float zoom = _zoomAction.ReadValue<float>();

		orbitalCamera.Zoom(zoom);
		orbitalCamera.Rotate(look.x, look.y);
	}
}
