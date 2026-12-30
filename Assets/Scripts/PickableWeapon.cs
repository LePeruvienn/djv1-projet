using UnityEngine;

public class PickableWeapon : MonoBehaviour, IInteractable
{
	[SerializeField] private WeaponData data;
	[SerializeField] private Outline outline;

	private void Start()
	{
		outline.enabled = false;
	}

	public void Interact(PlayerController player)
	{
		Debug.Log($"Picked up : {data.name}");

		player.PlayerWeapon.Equip(data);
	}

	public void Interact()
	{
		Debug.LogError("To Interact with a Weapon, PlayerController is required!");
	}

	public void SetHighlight(bool value)
	{
		outline.enabled = value;
	}
}
