using UnityEngine;

public class ZombieAttackManager : MonoBehaviour
{
	public enum AttackState
	{
		None,
		Scratching,
		Biting
	}

	[Header("Hurt Boxes")]
	[SerializeField] private EnemyHurtBox biteCollider;
	[SerializeField] private EnemyHurtBox scratchCollider;

	private AttackState _state = AttackState.None;

	public AttackState State => _state;

	public void BiteStart()
	{
		_state = AttackState.Biting;
	}

	public void ScratchStart()
	{
		_state = AttackState.Scratching;
	}

	public void BiteEnd()
	{
		if (_state != AttackState.Biting)
		{
			Debug.LogError("Called BiteEnd, but bite was not playing");
			return;
		}

		_state = AttackState.None;
	}

	public void ScratchEnd()
	{
		if (_state != AttackState.Scratching)
		{
			Debug.LogError("Called ScratchEnd, but scratch was not playing");
			return;
		}

		_state = AttackState.None;
	}
}
