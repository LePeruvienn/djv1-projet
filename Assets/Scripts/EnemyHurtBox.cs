using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyHurtBox : MonoBehaviour
{
	[SerializeField] private EnemyController parent = null;

	private Collider _collider = null;

	public Collider Collider => _collider;

	public int Damage => parent.Model.Data.AttackDamage;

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
