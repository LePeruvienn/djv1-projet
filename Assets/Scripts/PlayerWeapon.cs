using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Transform weaponOrigin = null;
	[SerializeField] private Transform aimHitPoint = null; // this is used for the IK constraints

	[Header("Raycast")]
	[SerializeField] private LayerMask entityMask;
	[SerializeField] private LayerMask wallMask;
	[SerializeField, Min(0f)] private float minAimTargetDistance = 3f;

	// internals
	private WeaponController _weapon = null;
	private LayerMask _shootMask = 0; // setted at Start()

	private bool _isAiming = false;
	private bool _isShooting = false;

	// components
	private CharacterAnimator _playerAnimator = null;
	private PlayerMovement _playerMovement = null;

	// getters
	public bool IsAiming => _isAiming;
	public bool HaveWeapon => _weapon != null;
	public int WeaponCapacity => (HaveWeapon) ? _weapon.Model.Data.Capacity : 0;

	public WeaponData WeaponData => (HaveWeapon) ? _weapon.Model.Data : null;

	private void Awake()
	{
		_playerAnimator = GetComponent<CharacterAnimator>();

		if (_playerAnimator == null)
			Debug.LogError("Failed to get PlayerAnimator");

		_playerMovement = GetComponent<PlayerMovement>();

		if (_playerMovement == null)
			Debug.LogError("Failed to get PlayerMovement");
	}

	private void Start()
	{
		_playerAnimator.SetHavePistol(_isAiming);

		// WARNING: This si not used anymore to change aim rotation (switched to IK)
		_playerAnimator.SetVerticalRotation(0.5f); // 0.5f cuase it's the center

		_shootMask = entityMask + wallMask;

		UpdatePlayerRotationMode(_isAiming);
	}

	private void Shoot()
	{
		if (HaveWeapon == false)
			return;

		bool success = _weapon.Fire(entityMask + wallMask);

		// If we  could not fire a bullet, we do not continue
		if (success == false)
			return;

		// play shoot animation
		_playerAnimator.PistolShoot();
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

		_playerAnimator.EnableIKAimConstraints(value && _weapon.Status != WeaponModel.State.Reloading);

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
		bool haveImpact = orbital.PerformRaycast(out RaycastHit hit, _shootMask,
		                                         minDistance: minAimTargetDistance);

		// Debug.Log($"Hit Distance : {hit.distance}");

		// Update position from hit (even if there is not hit, it will be the farest position)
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
		_weapon.UpdateCooldowns(Time.deltaTime);

		if (_weapon.Status != WeaponModel.State.Reloading)
		{
			_playerAnimator.SetIsReloading(false);
		}
	}

	public void DropCurrent()
	{
		if (HaveWeapon)
		{
			_weapon.Destroy();
			_weapon = null;
		}
	}
	
	public void Equip(WeaponData data)
	{
		if (HaveWeapon)
		{
			Debug.LogWarning("Equip a new weapon with dropping the previous one.");
			DropCurrent();
		}

		// Create new instance from data
		_weapon = new WeaponController(data, weaponOrigin);

		if (_weapon == null)
		{
			Debug.LogError("Failed to create WeaponController.");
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

		bool sucess = _weapon.Reload(bulletAmount);

		if(sucess)
		{
			_playerAnimator.SetIsReloading(true);
		}
	}
}
