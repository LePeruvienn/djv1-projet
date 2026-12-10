using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
	private class AimRacycastHit
	{
		public Vector3 point;
		public Vector3 normal;
		public bool haveImpact;

		public Transform transform;

		public AimRacycastHit(Vector3 point,
		                      Vector3 normal,
		                      bool haveImpact,
		                      Transform transform)
		{
			this.point = point;
			this.normal = normal;
			this.haveImpact = haveImpact;
			this.transform = transform;
		}
	}

	[Header("References")]
	[SerializeField] private Transform weaponOrigin = null;
	[SerializeField] private Transform aimHitPoint = null; // this is used for the IK constraints

	// internals
	private WeaponController _weapon = null;

	private bool _isAiming = false;
	private bool _isShooting = false;

	private AimRacycastHit _lastAimHitPoint = null;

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

		UpdatePlayerRotationMode(_isAiming);
	}

	private void Shoot()
	{
		if (HaveWeapon == false)
			return;

		bool success = _weapon.FireAt(_lastAimHitPoint.point,
		                              _lastAimHitPoint.normal,
		                              _lastAimHitPoint.haveImpact);

		// If we  could not fire a bullet, we do not continue
		if (success == false)
			return;

		// play shoot animation
		_playerAnimator.PistolShoot();

		Transform hitTransform = _lastAimHitPoint.transform;

		// Then we want to check if we hit an object
		if (hitTransform == null)
			return;

		// IF we hit an object we want to know if it's an enemy
		GameObject hitObj = hitTransform.gameObject;
		EnemyController enemy = hitObj.GetComponent<EnemyController>();

		if (enemy == null)
			return;

		enemy.TakeDamage(_lastAimHitPoint.point, 10);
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
		bool haveImpact = orbital.PerformRaycast(out RaycastHit hit);

		// Update position from hit (even if there is not hit, it will be the farest position)
		aimHitPoint.position = hit.point;

		// Then we update AimRacycastHit
		if (_lastAimHitPoint == null)
		{
			_lastAimHitPoint = new AimRacycastHit(hit.point, hit.normal, haveImpact, hit.transform);
		}
		else
		{
			_lastAimHitPoint.point = hit.point;
			_lastAimHitPoint.normal = hit.normal;
			_lastAimHitPoint.haveImpact = haveImpact;
			_lastAimHitPoint.transform = hit.transform;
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
