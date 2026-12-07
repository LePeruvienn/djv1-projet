using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
	[SerializeField] private Transform weaponOrigin;

	// internals
	private GameObject _weaponInstance = null;

	private bool _isAiming = false;
	private bool _isShooting = false;

	// components
	private PlayerAnimator _playerAnimator = null;
	private PlayerMovement _playerMovement = null;

	// getters
	public bool IsAiming => _isAiming;

	private void Awake()
	{
		_playerAnimator = GetComponent<PlayerAnimator>();

		if (_playerAnimator == null)
			Debug.LogError("Failed to get PlayerAnimator");

		_playerMovement = GetComponent<PlayerMovement>();

		if (_playerMovement == null)
			Debug.LogError("Failed to get PlayerMovement");
	}

	private void Start()
	{
		_playerAnimator.SetHavePistol(_isAiming);
		_playerAnimator.SetVerticalRotation(0.5f);

		UpdatePlayerRotationMode(_isAiming);
	}

	private void UpdatePlayerRotationMode(bool isAiming)
	{
		_playerMovement.SetRotationMode(isAiming ?
			PlayerMovement.RotationMode.FromCamera : PlayerMovement.RotationMode.FromInput);
	}

	public void SetIsAiming(bool value)
	{
		if (_isAiming == value)
		{
			return;
		}

		_playerAnimator.SetHavePistol(value);
	
		UpdatePlayerRotationMode(value);

		_playerMovement.QuickRotateSpeedEnabled = value;

		_isAiming = value;
	}

	public void SetIsShooting(bool value)
	{
		if (_isShooting == value)
		{
			return;
		}

		_playerAnimator.PistolShoot();

		_isShooting = value;
	}

	public void UpdateVerticalRotationFromCamera(OrbitalCamera camera)
	{
		float rotationX = camera.transform.localEulerAngles.x;
		
		// Set value between -180f and 180f
		float normalizedRotation = -1 * Mathf.DeltaAngle(0f, rotationX);

		float clampedRotation = Mathf.Clamp(normalizedRotation, -90f, 90f);
		float verticalRotation = (clampedRotation + 90f) / 180f;

		Debug.Log($"{rotationX}, {clampedRotation}, {verticalRotation}");

		_playerAnimator.SetVerticalRotation(verticalRotation);
	}

	public void DropCurrent()
	{
		if (_weaponInstance != null)
		{
			Destroy(_weaponInstance);
			_weaponInstance = null;
		}
	}
	
	public void Equip(WeaponData weapon)
	{
		_weaponInstance = Instantiate(weapon.Prefab, Vector3.zero, Quaternion.identity, weaponOrigin);

		if (_weaponInstance == null)
		{
			Debug.LogError("Failed to Instantiate Weapon Prefab");
		}
	}

	public void Shoot()
	{
		if (_isAiming == false)
			return;

		_playerAnimator.PistolShoot();
	}
}
