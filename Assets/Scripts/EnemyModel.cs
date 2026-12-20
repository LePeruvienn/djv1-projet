using UnityEngine;

public class EnemyModel
{
	private int _health = 1;
	private float _speed = 1f;

	private EnemyData _data;

	public EnemyData Data => _data;

	public int Health => _health;
	public float Speed => _speed;
	public bool IsDead => _health <= 0;

	private void SetValuesFromData(EnemyData data)
	{
		_health = data.Health;
		_speed = data.MoveSpeed;
		
		_data = data;
	}

	public EnemyModel(EnemyData data)
	{
		SetValuesFromData(data);
	}

	public void Reset()
	{
		SetValuesFromData(_data);
	}

	public bool TakeDamage(int damage)
	{
		_health -= damage;

		if (_health < 0)
		{
			_health = 0;
		}

		return IsDead;
	}
}
