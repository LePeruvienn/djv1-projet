using UnityEngine;

public class KillerController : EnemyController
{
	protected override void Update()
	{
		UpdateDestination();
	}
}
