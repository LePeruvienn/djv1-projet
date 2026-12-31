using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[Header("Camera References")]
	[SerializeField] private OrbitalCamera orbitalCamera = null;
	[SerializeField] private Transform cameraTarget = null;

	[Header("VFX")]
	[SerializeField] private ParticleSystem bloodSplash = null;

	// internals
	private bool _isLocked = false;


	// Input System
	private PlayerInputs _inputs = null;
	private InputAction _jumpAction = null;
	private InputAction _lookAction = null;
	private InputAction _moveAction = null;
	private InputAction _sprintAction = null;
	private InputAction _zoomAction = null;
	private InputAction _aimAction = null;
	private InputAction _shootAction = null;
	private InputAction _reloadAction = null;
	private InputAction _interactAction = null;

	// components
	private CharacterAnimator _characterAnimator = null;
	private PlayerMovement _playerMovement = null;
	private PlayerWeapon _playerWeapon = null;
	private PlayerInteraction _playerInteraction = null;

	// getters
	public CharacterAnimator CharacterAnimator => _characterAnimator;
	public PlayerMovement PlayerMovement => _playerMovement;
	public PlayerWeapon PlayerWeapon => _playerWeapon;

	public bool HaveWeapon => _playerWeapon.HaveWeapon;

	// getters & setters
	public bool IsLocked
	{
		get
		{
			return _isLocked;
		}
		set
		{
			_isLocked = value;

			// Set values to false
			if (_isLocked)
			{
				_characterAnimator.SetMoveSpeed(0f);
				_playerWeapon.UpdateAiming(false);
				_playerWeapon.UpdateShooting(false);
			}
		}
	}

	protected void Awake()
	{
		_inputs = new PlayerInputs();

		if (_inputs == null)
			Debug.LogError("Failed to construct PlayerInputs instance.");

		_characterAnimator = GetComponent<CharacterAnimator>();
		_playerMovement = GetComponent<PlayerMovement>();
		_playerWeapon = GetComponent<PlayerWeapon>();
		_playerInteraction = GetComponent<PlayerInteraction>();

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
		_reloadAction = _inputs.Player.Reload;
		_interactAction = _inputs.Player.Interact;

		Cursor.lockState =  CursorLockMode.Locked;

		orbitalCamera.SetTarget(cameraTarget);

		// if (startWeapon != null)
		// 	_playerWeapon.Equip(startWeapon);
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
		HandleInteract();
	}

	private void HandleWeapon()
	{
		if(_playerWeapon.HaveWeapon == false)
			return;

		_playerWeapon.UpdateCooldowns();

		// Do not use weapon when player is locked
		if (_isLocked)
			return;

		bool isAiming = _aimAction.IsPressed();
		bool isShooting = _shootAction.IsPressed();
		bool reloadPressed = _reloadAction.WasPressedThisFrame();

		_playerWeapon.UpdateAiming(isAiming);
		_playerWeapon.UpdateAimHitPoint(orbitalCamera);
		_playerWeapon.UpdateShooting(isShooting);

		if (reloadPressed)
		{
			// For know we reload the amount of capacity of current weapon
			int weaponCapacity = _playerWeapon.WeaponCapacity;
			_playerWeapon.Reload(weaponCapacity);
		}

		// Set camera horizontal offset for better aiming
		orbitalCamera.Status = (_playerWeapon.IsAiming) ?
			OrbitalCamera.State.Aiming : OrbitalCamera.State.Default;
	}

	private void HandleMovement()
	{
		if (_isLocked)
			return;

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

	private void HandleInteract()
	{
		bool interactPressed = _interactAction.WasPressedThisFrame();

		if (interactPressed)
		{
			_playerInteraction.TryInteract();
		}
	}

	public void TakeDamage(int damage, Vector3 hitpoint)
	{
		Debug.Log($"Player take {damage} damages ! ");

		Instantiate(bloodSplash, hitpoint, Quaternion.identity);
	}
}
