using UnityEngine;

public class PickableWeapon : Pickable
{
	[Header("Weapon")]
	[SerializeField] private WeaponData data;

	public override void Pickup(PlayerController player)
	{
		Debug.Log($"Picked up : {data.name}");

		player.PlayerWeapon.Equip(data);

		PlayPickupAnimation(player);
	}
}
