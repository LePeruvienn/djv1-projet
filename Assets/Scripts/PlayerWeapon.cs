using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Transform weaponOrigin = null;
	[SerializeField] private Transform aimHitPoint = null; // this is used for the IK constraints

	[Header("Raycast")]
	[SerializeField] private LayerMask entityMask;
	[SerializeField] private LayerMask wallMask;

	// internals
	private WeaponController _weapon = null;
	private LayerMask _shootMask = 0; // setted at Start()

	private bool _isAiming = false;
	private bool _isShooting = false;

	private ShootRaycastHit _lastShootRaycastHit = null;

	// components
	private CharacterAnimator _playerAnimator = null;
	private PlayerMovement _playerMovement = null;

	// getters
	public bool IsAiming => _isAiming;
	public bool HaveWeapon => _weapon != null;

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
		_playerAnimator.SetVerticalRotation(0.5f);

		_shootMask = entityMask + wallMask;

		UpdatePlayerRotationMode(_isAiming);
	}

	private void Shoot()
	{
		if (HaveWeapon == false)
			return;

		ShootRaycastHit hit = _lastShootRaycastHit;

		bool success = _weapon.FireAt(hit.Point,
		                              hit.Normal,
		                              hit.Impact);

		// If we  could not fire a bullet, we do not continue
		if (success == false)
			return;

		// play shoot animation
		_playerAnimator.PistolShoot();

		if (hit.Enemy != null)
		{
			HitBox.AreaType hitArea = (hit.HitBox != null) ? hit.HitBox.Area : HitBox.AreaType.Unknown;
			hit.Enemy.TakeDamage(hit.Point, hitArea , 1);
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
		bool haveImpact = orbital.PerformRaycast(out RaycastHit hit, _shootMask);

		// Update position from hit (even if there is not hit, it will be the farest position)
		aimHitPoint.position = hit.point;

		// Then we update AimRacycastHit
		if (_lastShootRaycastHit == null)
		{
			_lastShootRaycastHit = new ShootRaycastHit(hit, haveImpact, entityMask, wallMask);
		}
		else
		{
			_lastShootRaycastHit.UpdateValues(hit, haveImpact, entityMask, wallMask);
		}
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
