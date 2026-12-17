using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterNavigation))]
[RequireComponent(typeof(CharacterAnimator))]
[RequireComponent(typeof(RagdollController))]
public class EnemyController : MonoBehaviour, ILivingEntity
{
	[SerializeField] protected Transform target;

	[Header("Statistics")]
	[SerializeField] protected EnemyData data;

	[Header("VFX")]
	[SerializeField] protected ParticleSystem bloodSplash = null;

	// internals
	protected EnemyModel _model = null;

	// components
	protected CharacterNavigation _characterNavigation = null;
	protected CharacterAnimator _characterAnimator = null;
	protected RagdollController _ragdollController = null;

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

		_characterNavigation.Speed = data.Speed;
	}

	// TODO: Maybe remove from class ?
	protected virtual void Update()
	{
		UpdateDestination();
	}

	protected void UpdateDestination()
	{
		if(target != null && _model.IsDead == false)
		{
			_characterNavigation.SetDestination(target.position);
		}
	}

	protected void PlayHitAnimation(HitBox.AreaType area)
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

	public bool TakeDamage(int damage, Vector3 hitPoint = default(Vector3), HitBox.AreaType hitArea = HitBox.AreaType.Unknown)
	{
		Instantiate(bloodSplash, hitPoint, Quaternion.identity);

		PlayHitAnimation(hitArea);
		
		_model.TakeDamage(damage);

		Debug.Log($"Enemy health : {_model.Health}");

		if (_model.IsDead)
		{
			_characterAnimator.Enabled = false;
			_ragdollController.Enabled = true;
			_characterNavigation.Enabled = false;
		}

		return _model.IsDead;
	}
}
