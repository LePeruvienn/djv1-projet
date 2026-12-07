using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[Header("Camera References")]
	[SerializeField] private OrbitalCamera orbitalCamera = null;
	[SerializeField] private Transform cameraTarget = null;

	// Input System
	private PlayerInputs _inputs = null;
	private InputAction _jumpAction = null;
	private InputAction _lookAction = null;
	private InputAction _moveAction = null;
	private InputAction _sprintAction = null;
	private InputAction _zoomAction = null;
	private InputAction _aimAction = null;
	private InputAction _shootAction = null;

	// components
	private PlayerMovement _playerMovement = null;
	private PlayerWeapon _playerWeapon = null;

	protected void Awake()
	{
		_inputs = new PlayerInputs();

		if (_inputs == null)
			Debug.LogError("Failed to construct PlayerInputs instance.");

		_playerMovement = GetComponent<PlayerMovement>();
		_playerWeapon = GetComponent<PlayerWeapon>();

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
		_aimAction = _inputs.Player.Aim;
		_shootAction = _inputs.Player.Shoot;

		Cursor.lockState =  CursorLockMode.Locked;

		orbitalCamera.SetTarget(cameraTarget);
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
		HandleWeapon();
	}

	private void HandleWeapon()
	{
		bool isAiming = _aimAction.IsPressed();

		_playerWeapon.SetIsAiming(isAiming);

		if (isAiming)
		{
			bool isShooting = _shootAction.IsPressed();
			_playerWeapon.SetIsShooting(isShooting);

			// Update vertical position for animation blend
			_playerWeapon.UpdateVerticalRotationFromCamera(orbitalCamera);
		}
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
