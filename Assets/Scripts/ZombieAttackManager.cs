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

	private void Start()
	{
		biteCollider.Enabled = false;
		scratchCollider.Enabled = false;
	}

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

	public void BiteHurtBoxStart()
	{
		biteCollider.Enabled = true;
	}

	public void BiteHurtBoxEnd()
	{
		biteCollider.Enabled = false;
	}

	public void ScratchHurtBoxStart()
	{
		scratchCollider.Enabled = true;
	}

	public void ScratchHurtBoxEnd()
	{
		scratchCollider.Enabled = false;
	}
}
