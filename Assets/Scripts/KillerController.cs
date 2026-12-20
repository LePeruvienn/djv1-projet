using UnityEngine;

public class KillerController : EnemyController
{
	protected override void Start()
	{
		base.Start();

		// a killer has always a knife :)
		_characterAnimator.SetHaveKnife(true);
		// but not stabbing with it yet :'(
		_characterAnimator.SetIsStabbing(false);
	}

	private void Update()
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
}
