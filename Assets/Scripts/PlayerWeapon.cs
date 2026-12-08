using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
	[SerializeField] private Transform weaponOrigin = null;
	[SerializeField] private Transform aimHitPoint = null;

	// internals
	private GameObject _weaponObject = null;
	private Weapon _weaponInstance = null;

	private bool _isAiming = false;
	private bool _isShooting = false;

	// components
	private PlayerAnimator _playerAnimator = null;
	private PlayerMovement _playerMovement = null;

	// getters
	public bool IsAiming => _isAiming;
	public bool HaveWeapon => (_weaponInstance != null);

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

	private void Shoot()
	{
		if (HaveWeapon == false)
		{
			return;
		}

		bool sucess = _weaponInstance.Fire(out Vector3 dir);

		Debug.Log($"Shoot : {sucess} : {_weaponInstance.BulletAmount} : {_weaponInstance.Status}");

		if (sucess)
		{
			_playerAnimator.PistolShoot();
		}
	}

	private void UpdatePlayerRotationMode(bool isAiming)
	{
		_playerMovement.SetRotationMode(isAiming ?
			PlayerMovement.RotationMode.FromCamera : PlayerMovement.RotationMode.FromInput);
	}

	public void UpdateAiming(bool value)
	{
		if(HaveWeapon == false)
		{
			value = false;
		}

		_playerAnimator.EnableIKAimConstraints(value && _weaponInstance.Status != Weapon.State.Reloading);

		if (_isAiming == value)
		{
			return;
		}

		_playerAnimator.SetHavePistol(value);
		UpdatePlayerRotationMode(value);
		_playerMovement.QuickRotateSpeedEnabled = value;

		_isAiming = value;
	}

	public void UpdateAimHitPoint(OrbitalCamera orbital)
	{
		orbital.PerformRaycast(out RaycastHit hit);
		aimHitPoint.position = hit.point;
	}

	public void UpdateShooting(bool value)
	{
		// Cannot shoot if we are not aiming and having a weapon
		if (_isAiming == false || HaveWeapon == false)
		{
			value = false;
		}

		if(value)
		{
			Shoot();
		}

		_isShooting = value;
	}

	public void UpdateCooldowns()
	{
		_weaponInstance.UpdateCooldowns(Time.deltaTime);

		if (_weaponInstance.Status != Weapon.State.Reloading)
		{
			_playerAnimator.SetIsReloading(false);
		}
	}

	public void UpdateVerticalRotationFromCamera(OrbitalCamera camera)
	{
		float rotationX = camera.transform.localEulerAngles.x;
		
		// Set value between -180f and 180f
		float normalizedRotation = -1 * Mathf.DeltaAngle(0f, rotationX);

		float clampedRotation = Mathf.Clamp(normalizedRotation, -90f, 90f);
		float verticalRotation = (clampedRotation + 90f) / 180f;

		_playerAnimator.SetVerticalRotation(verticalRotation);
	}

	public void DropCurrent()
	{
		if (_weaponInstance != null)
		{
			Destroy(_weaponObject);
			_weaponObject = null;
			_weaponInstance = null; // maybe have 1 instance for evry object ???
		}
	}
	
	public void Equip(WeaponData data)
	{
		if (data == null)
		{
			Debug.LogError("Tried to Equiped a new weapon with null data.");
			return;
		}

		_weaponInstance = new Weapon(data);

		_weaponObject = Instantiate(data.Prefab, Vector3.zero, Quaternion.identity, weaponOrigin);
		_weaponObject.transform.localPosition = Vector3.zero;
		_weaponObject.transform.localRotation = Quaternion.identity;

		if (_weaponObject == null || _weaponInstance == null)
		{
			Debug.LogError("Failed to Equip Weapon");
			return;
		}

		Debug.Log($"Player Equipped Weapon : {data.Label}");
	}

	public void Reload(int bulletAmount)
	{
		if(HaveWeapon == false)
		{
			return;
		}

		bool sucess = _weaponInstance.StartReload(bulletAmount);

		if(sucess)
		{
			_playerAnimator.SetIsReloading(true);
		}
	}
}
