using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Game/Enemy")]
public class EnemyData : ScriptableObject
{
	[SerializeField, Min(1)] private int health = 100;
	[SerializeField, Min(0f)] private float speed = 2f;

	public int Health => health;
	public float Speed => speed;
}
