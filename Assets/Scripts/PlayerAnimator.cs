using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
	[SerializeField] private Animator animator = null;
	[SerializeField] private float damping = 1f;

	private static readonly int _moveSpeedHash = Animator.StringToHash("MoveSpeed");

	private static readonly int _moveXAxisHash = Animator.StringToHash("MoveXAxis");
	private static readonly int _moveYAxisHash = Animator.StringToHash("MoveYAxis");

	private static readonly int _havePistol = Animator.StringToHash("HavePistol");
	private static readonly int _pistolShoot = Animator.StringToHash("PistolShoot");

	private static readonly int _verticalRotation = Animator.StringToHash("VerticalRotation");

	private void OnValidate()
	{
		if (animator == null)
		{
			Debug.LogError("PlayerAnimator have not Animator reference!!");
		}
	}

	public void SetMoveSpeed(float speed)
	{
		animator.SetFloat(_moveSpeedHash, speed);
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

	public void SetHavePistol(bool value)
	{
		animator.SetBool(_havePistol, value);
	}

	public void PistolShoot()
	{
		animator.SetTrigger(_pistolShoot);
	}

	public void SetVerticalRotation(float value)
	{
		if (value > 1f || value < 0f)
		{
			Debug.LogWarning("Player Animator vertical rotation bad value");
		}

		animator.SetFloat(_verticalRotation, Mathf.Clamp01(value));
	}
}
