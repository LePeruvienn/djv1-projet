using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterNavigation))]
public class EnemyController : MonoBehaviour
{
	[SerializeField] private Transform target;

	private CharacterNavigation _characterNavigation = null;

	private void Awake()
	{
		_characterNavigation = GetComponent<CharacterNavigation>();
	}

	private void Update()
	{
		if(target != null)
		{
			_characterNavigation.SetDestination(target.position);
		}
	}

	public void TakeDamage(Vector3 hitPoint, int damage)
	{
		Debug.Log("Eney Take damage !");
	}
}
