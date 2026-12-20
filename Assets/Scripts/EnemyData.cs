using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Game/Enemy")]
public class EnemyData : ScriptableObject
{
	[Header("Statistics")]
	[SerializeField, Min(1)] private int health = 100;
	[SerializeField, Min(0f)] private float moveSpeed = 2f;
	[SerializeField, Min(0f)] private float rotateSpeed = 120f; // degrees

	[Header("Attack")]
	[SerializeField, Min(1)] private int attackDamage = 1;
	[SerializeField, Min(0.1f)] private float attackDistance = 1f;
	[SerializeField, Min(0.1f)] private float attackCooldown = 1f;

	public int Health => health;
	public float MoveSpeed => moveSpeed;
	public float RotateSpeed => rotateSpeed;

	public int AttackDamage => attackDamage;
	public float AttackDistance => attackDistance;
	public float AttackCooldown => attackCooldown;
}
