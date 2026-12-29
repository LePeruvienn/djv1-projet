using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterNavigation))]
[RequireComponent(typeof(CharacterAnimator))]
[RequireComponent(typeof(RagdollController))]
public class EnemyController : MonoBehaviour, ILivingEntity
{
	[SerializeField] private Transform target;

	[Header("Statistics")]
	[SerializeField] private EnemyData data;

	[Header("VFX")]
	[SerializeField] private ParticleSystem bloodSplash = null;

	// internals
	private EnemyModel _model = null;

	private float _sqrAttackDistance = 0f; // setted at start

	// components
	protected CharacterNavigation _characterNavigation = null;
	protected CharacterAnimator _characterAnimator = null;
	protected RagdollController _ragdollController = null;

	// getters
	public Transform Target => target;
	public EnemyModel Model => _model;

	// specials getters & setters
	protected bool IsInAttackRange
	{
		get
		{
			float sqrTargetDistance = Vector3.SqrMagnitude(transform.position - Target.position);
			return sqrTargetDistance <= _sqrAttackDistance;
		}
	}

	// maybe remove from class ?
	protected virtual void Awake()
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

	protected virtual void Start()
	{
		_characterNavigation.Speed = data.MoveSpeed;
		_characterNavigation.AngularSpeed = data.RotateSpeed;

		_sqrAttackDistance = Model.Data.AttackDistance * Model.Data.AttackDistance;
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

	protected void RotateTowardsTarget()
	{
		if (Target == null)
			return;

		Vector3 targetDir = (Target.position - transform.position).normalized;
		targetDir.y = 0;

		Quaternion targetRotation = Quaternion.LookRotation(targetDir, transform.up);

		transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation,
		                                              Model.Data.RotateSpeed * Time.deltaTime);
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
			_characterNavigation.AgentEnabled = false;
		}

		return _model.IsDead;
	}
}
