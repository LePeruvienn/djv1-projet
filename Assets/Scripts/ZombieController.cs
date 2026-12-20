using UnityEngine;

public class ZombieController : EnemyController
{
	[Header("Zombie")]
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

		if (IsInAttackRange)
		{
			_characterAnimator.TriggerScratch();
			attackManager.ScratchStart();

			if (_characterNavigation.IsStopped == false)
				_characterNavigation.IsStopped = true;
		}
		else
		{
			if (_characterNavigation.IsStopped)
				_characterNavigation.IsStopped = false;

			UpdateDestination();
		}
	}
}
