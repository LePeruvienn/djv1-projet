using UnityEngine;

public class KillerAttackManager : MonoBehaviour
{
	[SerializeField] private Knife knife = null;

	public void EnableKnifeCollision()
	{
		knife.Collider.enabled = true;
	}

	public void DisableKnifeCollision()
	{
		knife.Collider.enabled = false;
	}
}
