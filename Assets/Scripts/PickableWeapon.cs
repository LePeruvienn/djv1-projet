using UnityEngine;

public class PickableWeapon : MonoBehaviour, IInteractable
{
	[SerializeField] private WeaponData data;
	[SerializeField] private Outline outline;

	private void Start()
	{
		outline.enabled = false;
	}

	public void Interact()
	{
		Debug.Log($"Picked up : {data.name}");
	}

	public void SetHighlight(bool value)
	{
		outline.enabled = value;
	}
}
