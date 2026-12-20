using UnityEngine;

public class ZombieController : EnemyController
{
	private void Update()
	{
		if (Model.IsDead)
			return;

		UpdateDestination();

		if (IsInAttackRange)
		{
			RotateTowardsTarget();
		}
		else
		{
			// ...
		}
	}
}
