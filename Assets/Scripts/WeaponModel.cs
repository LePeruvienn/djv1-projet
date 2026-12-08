using UnityEngine;

public class WeaponModel
{
	public enum State
	{
		Ready,
		OnCooldown,
		Reloading
	}

	// internals
	private WeaponData _data = null;
	private State _state = State.Ready;
	private int _bulletAmount = 0;

	private float _shootTime = 0f;
	private float _reloadTime = 0f;

	private int _currentReloadAddedBullets = 0;

	// getters
	public WeaponData Data => _data;
	public State Status => _state;
	public int BulletAmount => _bulletAmount;
	public bool CanFire => (_state != State.OnCooldown && _state != State.Reloading && _bulletAmount > 0);


	public WeaponModel(WeaponData data)
	{
		_data = data;

		_bulletAmount = data.Capacity;
		_state = State.Ready;
	}

	public void UpdateCooldowns(float deltaTime)
	{
		switch (_state)
		{
			case State.OnCooldown:
				_shootTime -= deltaTime;

				if (_shootTime <= 0f)
				{
					_shootTime = 0f;
					_state = State.Ready;
				}
				break;

			case State.Reloading:
				_reloadTime -= deltaTime;

				if (_reloadTime <= 0f)
				{
					_reloadTime = 0f;
					_shootTime = 0f; // To ensure we can instant shoot after
					_bulletAmount = Mathf.Min(_bulletAmount + _currentReloadAddedBullets, _data.Capacity); // cap at capacity
					_currentReloadAddedBullets = 0;
					_state = State.Ready;
				}
				break;
		}
	}

	public bool Fire(out Vector3 dir)
	{
		dir = Vector3.zero;

		if (CanFire == false)
		{
			return false;
		}

		_shootTime = _data.ShootCooldown;
		_state = State.OnCooldown;

		_bulletAmount -= 1;

		dir = Vector3.forward;

		return true;
	}

	public bool StartReload(int addedBullets)
	{
		if (_state == State.Reloading || _bulletAmount >= _data.Capacity || addedBullets == 0)
			return false;

		if (addedBullets < 0)
		{
			Debug.LogError("Tried to reload a negative number of bullets.");
			return false;
		}

		_currentReloadAddedBullets = addedBullets;
		_reloadTime = _data.ReloadDuration;

		_state = State.Reloading;

		return true;
	}
}
