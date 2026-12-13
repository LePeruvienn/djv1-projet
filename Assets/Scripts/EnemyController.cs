using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterNavigation))]
[RequireComponent(typeof(CharacterAnimator))]
[RequireComponent(typeof(RagdollController))]
public class EnemyController : MonoBehaviour
{
	[SerializeField] private Transform target;

	[Header("Statistics")]
	[SerializeField] private EnemyData data;

	[Header("VFX")]
	[SerializeField] private ParticleSystem bloodSplash = null;

	// internals
	private EnemyModel _model = null;

	// components
	private CharacterNavigation _characterNavigation = null;
	private CharacterAnimator _characterAnimator = null;
	private RagdollController _ragdollController = null;

	private void Awake()
	{
		_characterNavigation = GetComponent<CharacterNavigation>();
		_characterAnimator = GetComponent<CharacterAnimator>();
		_ragdollController = GetComponent<RagdollController>();

		if (data != null)
		{
			_model = new EnemyModel(data);
		}
		else
		{
			Debug.LogError("EnemyController data is null!!");
		}
	}

	private void Start()
	{
		_characterNavigation.Speed = data.Speed;
	}

	private void Update()
	{
		if(target != null && _model.IsDead == false)
		{
			_characterNavigation.SetDestination(target.position);
		}
	}

	private void PlayHitAnimation(HitBox.AreaType area)
	{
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

	public void TakeDamage(Vector3 hitPoint, HitBox.AreaType area, int damage)
	{
		Instantiate(bloodSplash, hitPoint, Quaternion.identity);

		PlayHitAnimation(area);
		
		_model.TakeDamage(damage);

		Debug.Log($"Enemy health : {_model.Health}");

		if (_model.IsDead)
		{
			_characterAnimator.Enabled = false;
			_ragdollController.Enabled = true;
			_characterNavigation.Enabled = false;
		}
	}
}
