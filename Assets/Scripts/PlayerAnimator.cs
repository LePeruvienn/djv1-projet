using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
	[SerializeField] private Animator animator = null;
	[SerializeField] private float damping = 1f;

	private static readonly int _moveXAxisHash = Animator.StringToHash("MoveXAxis");
	private static readonly int _moveYAxisHash = Animator.StringToHash("MoveYAxis");

	private void OnValidate()
	{
		if (animator == null)
		{
			Debug.LogError("PlayerAnimator have not Animator reference!!");
		}
	}

	public void SetMoveAxis(float x, float y)
	{
		SetMoveAxis(new Vector2(x, y));
	}

	public void SetMoveAxis(Vector2 move)
	{
		animator.SetFloat(_moveXAxisHash, move.x, damping, Time.deltaTime);
		animator.SetFloat(_moveYAxisHash, move.y, damping, Time.deltaTime);
	}
}
