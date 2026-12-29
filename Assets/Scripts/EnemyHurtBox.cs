using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyHurtBox : MonoBehaviour
{
	// Debug
	private enum Status { Enabled, Disabled }

	[Header("Debug")]
	[SerializeField] private Status state = Status.Disabled;

	[Header("References")]
	[SerializeField] private EnemyController parent = null;

	private Collider _collider = null;

	public int Damage => parent.Model.Data.AttackDamage;

	public bool Enabled
	{
		get
		{
			return _collider.enabled;
		}
		set
		{
			state = (value) ? Status.Enabled : Status.Disabled;
			_collider.enabled = value;
		}
	}

	private void Awake()
	{
		_collider = GetComponent<Collider>();

		_collider.isTrigger = true; // we force it to trigger
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.TryGetComponent<PlayerController>(out PlayerController player))
		{
			player.TakeDamage(Damage, _collider.bounds.center);
		}
	}
}
