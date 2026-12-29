using UnityEngine;

public class PickableWeapon : MonoBehaviour, IInteractable
{
	[SerializeField] private WeaponData data;

	public void Interact()
	{
		Debug.Log($"Picked up : {data.name}");
	}
}
