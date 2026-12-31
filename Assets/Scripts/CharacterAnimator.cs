using UnityEngine;
using UnityEngine.Animations.Rigging;
using System.Collections;
using System.Collections.Generic;

public class CharacterAnimator : MonoBehaviour
{
	private static readonly int _moveSpeedHash = Animator.StringToHash("MoveSpeed");

	private static readonly int _moveXAxisHash = Animator.StringToHash("MoveXAxis");
	private static readonly int _moveYAxisHash = Animator.StringToHash("MoveYAxis");

	private static readonly int _havePistolHash = Animator.StringToHash("HavePistol");
	private static readonly int _pistolShootHash = Animator.StringToHash("PistolShoot");
	private static readonly int _isReloadingHash = Animator.StringToHash("isReloading");

	private static readonly int _verticalRotationHash = Animator.StringToHash("VerticalRotation");

	private static readonly int _hitHead = Animator.StringToHash("HitHead");
	private static readonly int _hitChest = Animator.StringToHash("HitChest");
	private static readonly int _hitStomach = Animator.StringToHash("HitStomach");
	private static readonly int _hitShoudlerL = Animator.StringToHash("HitShoulderL");
	private static readonly int _hitShoudlerR = Animator.StringToHash("HitShoulderR");

	private static readonly int _haveKnifeHash = Animator.StringToHash("HaveKnife");
	private static readonly int _isStabbingHash = Animator.StringToHash("IsStabbing");
	// private static readonly int _stabSpeedHash = Animator.StringToHash("StabSpeed");

	private static readonly int _biteHash = Animator.StringToHash("Bite");
	private static readonly int _scratchHash = Animator.StringToHash("Scratch");

	private static readonly int _pickupHash = Animator.StringToHash("Pickup");
	private static readonly int _pickupOnFloorHash = Animator.StringToHash("PickupOnFloor");

	[Header("Animations")]
	[SerializeField] private Animator animator = null;
	[SerializeField] private float damping = 1f;

	[Header("IK Constraints")]
	[SerializeField] private Rig aimRigConstraint = null;
	[SerializeField, Range(0f, 1f)] private float aimRigConstraintWeight = 1f;

	// getters & setters
	public bool Enabled
	{
		get { return animator.enabled; }
		set { animator.enabled = value; }
	}

	private void OnValidate()
	{
		if (animator == null)
		{
			Debug.LogError("PlayerAnimator have not Animator reference!!");
		}
	}

	private void Start()
	{
		if(aimRigConstraint != null)
		{
			EnableIKAimConstraints(false);
		}
	}

	// ---------------
	// --- Helpers ---
	// ---------------

	public int FindLayer(int stateHash)
	{
		for (int i = 0; i < animator.layerCount; i++)
		{
			if (animator.HasState(i, stateHash))
				return i;
		}

		return -1;
	}

	public bool IsInState(int stateHash, int layer)
	{
		AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
		return info.shortNameHash == stateHash;
	}

	public float GetStateNormalizedTime(int layer)
	{
		AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
		return info.normalizedTime;
	}

	// exposed for script to wait for animation
	public IEnumerator WaitAnimation(int stateHash)
	{
		int layer = FindLayer(stateHash);

		if (layer < 0)
		{
			Debug.LogError("Could not find animator layer");
			yield break;
		}

		// Wait for animation to play
		while (!IsInState(stateHash, layer))
			yield return null;

		// Wait for animation to finish
		while (IsInState(stateHash, layer) && GetStateNormalizedTime(layer) < 1f)
			yield return null;
	}

	// --------------------------
	// --- Animator Parameter ---
	// --------------------------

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
		animator.SetBool(_havePistolHash, value);
	}

	public void PistolShoot()
	{
		animator.SetTrigger(_pistolShootHash);
	}

	public void SetVerticalRotation(float value)
	{
		if (value > 1f || value < 0f)
		{
			Debug.LogWarning("Player Animator vertical rotation bad value");
		}

		animator.SetFloat(_verticalRotationHash, Mathf.Clamp01(value));
	}

	public void SetIsReloading(bool value)
	{
		animator.SetBool(_isReloadingHash, value);
	}

	public void EnableIKAimConstraints(bool enabled = true)
	{
		if (aimRigConstraint == null)
		{
			Debug.LogError("Current character has no IK rig.");
			return;
		}

		aimRigConstraint.weight = enabled ? aimRigConstraintWeight : 0f;
	}

	public void TriggerHitHead()
	{
		animator.SetTrigger(_hitHead);
	}

	public void TriggerHitChest()
	{
		animator.SetTrigger(_hitChest);
	}

	public void TriggerHitStomach()
	{
		animator.SetTrigger(_hitStomach);
	}

	public void TriggerHitShoudlerL()
	{
		animator.SetTrigger(_hitShoudlerL);
	}

	public void TriggerHitShoudlerR()
	{
		animator.SetTrigger(_hitShoudlerR);
	}

	public void SetHaveKnife(bool value)
	{
		animator.SetBool(_haveKnifeHash, value);
	}

	public void SetIsStabbing(bool value)
	{
		animator.SetBool(_isStabbingHash, value);
	}

	// public void SetStabSpeed(float value)
	// {
	// 	animator.SetFloat(_stabSpeedHash, value);
	// }

	public void TriggerBite()
	{
		animator.SetTrigger(_biteHash);
	}

	public void TriggerScratch()
	{
		animator.SetTrigger(_scratchHash);
	}

	public void TriggerPickup()
	{
		animator.SetTrigger(_pickupHash);
	}

	public int TriggerPickupOnFloor()
	{
		animator.SetTrigger(_pickupOnFloorHash);

		return _pickupOnFloorHash; // we return the animator hash
	}
}
