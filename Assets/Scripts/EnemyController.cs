using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterNavigation))]
[RequireComponent(typeof(CharacterAnimator))]
public class EnemyController : MonoBehaviour
{
	[SerializeField] private Transform target;

	[Header("VFX")]
	[SerializeField] private ParticleSystem bloodSplash = null;

	private CharacterNavigation _characterNavigation = null;
	private CharacterAnimator _characterAnimator = null;

	private void Awake()
	{
		_characterNavigation = GetComponent<CharacterNavigation>();
		_characterAnimator = GetComponent<CharacterAnimator>();
	}

	private void Update()
	{
		if(target != null)
		{
			_characterNavigation.SetDestination(target.position);
		}
	}

	public void TakeDamage(Vector3 hitPoint, HitBox.AreaType area, int damage)
	{
		Debug.Log("Eney Take damage !");

		Instantiate(bloodSplash, hitPoint, Quaternion.identity);

		switch(area)
		{
			case HitBox.AreaType.Head:
				_characterAnimator.TriggerHitHead();
				break;

			case HitBox.AreaType.Chest:
				_characterAnimator.TriggerHitChest();
				break;

			case HitBox.AreaType.ShoudlerLeft:
				_characterAnimator.TriggerHitShoudlerL();
				break;

			case HitBox.AreaType.ShoudlerRight:
				_characterAnimator.TriggerHitShoudlerR();
				break;

			case HitBox.AreaType.Stomach:
				_characterAnimator.TriggerHitStomach();
				break;

			default:
				break;
		}
	}
}
