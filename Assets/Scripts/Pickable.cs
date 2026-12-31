using UnityEngine;
using System.Collections;

public abstract class Pickable : MonoBehaviour, IInteractable
{
	[Header("Pickable")]
	[SerializeField] private bool isOnFloor = false;
	[SerializeField] private Outline outline;

	// internal
	private Coroutine _pickupRoutine = null;

	public bool IsOnFloor
	{
		get { return isOnFloor; }
		set { isOnFloor = value; }
	}

	private void Start()
	{
		outline.enabled = false;
	}

	public abstract void Pickup(PlayerController player);

	protected void PlayPickupAnimation(PlayerController player)
	{
		if (isOnFloor == false)
		{
			player.CharacterAnimator.TriggerPickup();
			return;
		}
		else
		{
			if (_pickupRoutine == null)
				_pickupRoutine = StartCoroutine(HandlePickupOnFloor(player));
		}
	}

	IEnumerator HandlePickupOnFloor(PlayerController player)
	{
		player.IsLocked = true;

		CharacterAnimator animator = player.CharacterAnimator;

		int hash = animator.TriggerPickupOnFloor();

		// NOTE: This is only working cause name and parameter and state hash matches
		yield return animator.WaitAnimation(hash);

		player.IsLocked = false;

		_pickupRoutine = null;
	}

	// --- IInteractable ---

	public void Interact(PlayerController player)
	{
		Pickup(player);
	}

	public void Interact()
	{
		Debug.LogError("To Interact with a Pickable, PlayerController is required!");
	}

	public void SetHighlight(bool value)
	{
		outline.enabled = value;
	}
}
