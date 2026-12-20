using UnityEngine;

public class KillerController : EnemyController
{
	private float _sqrAttackDistance = 0f; // setted at start

	private bool IsInAttackRange
	{
		get
		{
			float sqrTargetDistance = Vector3.SqrMagnitude(transform.position - Target.position);
			return sqrTargetDistance <= _sqrAttackDistance;
		}
	}

	protected void Start()
	{
		_sqrAttackDistance = Model.Data.AttackDistance * Model.Data.AttackDistance;

		// a killer has always a knife :)
		_characterAnimator.SetHaveKnife(true);
		// but not stabbing with it yet :'(
		_characterAnimator.SetIsStabbing(false);
	}

	protected override void Update()
	{
		if (Model.IsDead)
			return;

		UpdateDestination();

		if (IsInAttackRange)
		{
			RotateTowardsTarget();
			_characterAnimator.SetIsStabbing(true);
		}
		else
		{
			_characterAnimator.SetIsStabbing(false);
		}
	}

	private void RotateTowardsTarget()
	{
		Vector3 targetDir = (Target.position - transform.position).normalized;
		targetDir.y = 0;

		Quaternion targetRotation = Quaternion.LookRotation(targetDir, transform.up);

		transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation,
		                                              Model.Data.RotateSpeed * Time.deltaTime);
	}
}
