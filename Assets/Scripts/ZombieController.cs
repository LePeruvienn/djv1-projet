using UnityEngine;

public class ZombieController : EnemyController
{
	[Header("Attack")]
	[SerializeField, Range(0f, 180f)] private float lookAngle;

	[Header("References")]
	[SerializeField] private ZombieAttackManager attackManager = null;


	private void OnValidate()
	{
		if(attackManager == null)
			Debug.LogError("ZombieControler doest not have ZombieAttackManager reference");
	}

	private void Update()
	{
		if (Model.IsDead)
			return;

		if (attackManager.State != ZombieAttackManager.AttackState.None)
			return;

		if (IsInAttackRange == false)
		{
			if (_characterNavigation.IsStopped)
				_characterNavigation.IsStopped = false;

			UpdateDestination();

			return;
		}

		if (_characterNavigation.IsStopped == false)
			_characterNavigation.IsStopped = true;

		RotateTowardsTarget();

		if (Target == null)
			return;

		if (IsLookingTowardsTarget() == true)
		{
			_characterAnimator.TriggerScratch();
			attackManager.ScratchStart();
		}
	}

	private bool IsLookingTowardsTarget()
	{
		if (Target == null)
			return false;

		Vector3 targetDir = Target.position - transform.position;
		Vector3 forward   =  transform.forward;

		targetDir.y = 0f;
		forward.y   = 0f;

		float angle = Vector3.Angle(targetDir, forward);

		Debug.Log($"Angle: {angle}");

		return angle < lookAngle;
	}
}
