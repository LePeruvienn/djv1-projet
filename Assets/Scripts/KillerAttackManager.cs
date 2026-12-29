using UnityEngine;

public class KillerAttackManager : MonoBehaviour
{
	[SerializeField] private EnemyHurtBox knife = null;

	public void EnableKnifeCollision()
	{
		knife.Enabled = true;
	}

	public void DisableKnifeCollision()
	{
		knife.Enabled = false;
	}
}
