using UnityEngine;

public class ZombieController : EnemyController
{
	private enum AttackMode
	{
		Bite,
		Scratch,
		Both
	}

	[Header("Attack")]
	[SerializeField, Range(0f, 180f)] private float lookAngle;
	[SerializeField] private AttackMode attackMode = AttackMode.Scratch;
	[SerializeField, Range(0f, 1f)] private float scratchChance = 0.5f;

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
			PerformAttack();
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

		return angle < lookAngle;
	}

	private void PerformAttack()
	{
		AttackMode mode = attackMode;

		if (mode == AttackMode.Both)
		{
			bool doBite = Random.value > scratchChance;
			mode = (doBite) ? AttackMode.Bite : AttackMode.Scratch;
		}

		switch (mode)
		{
			case AttackMode.Bite:
				_characterAnimator.TriggerBite();
				attackManager.BiteStart();
				break;

			case AttackMode.Scratch:
				_characterAnimator.TriggerScratch();
				attackManager.ScratchStart();
				break;

			default:
				Debug.LogError("Failed to choose between attack");
				break;
		}
	}
}
