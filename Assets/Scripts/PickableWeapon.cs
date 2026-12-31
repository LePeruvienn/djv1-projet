using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PickableWeapon : Pickable
{
	[Header("Weapon")]
	[SerializeField] private WeaponData data;

	public override void Pickup(PlayerController player)
	{
		Debug.Log($"Picked up : {data.name}");

		if (player.HaveWeapon)
		{
			WeaponData oldWeapon = player.PlayerWeapon.WeaponData;
			player.PlayerWeapon.DropCurrent();
		}

		player.PlayerWeapon.Equip(data);

		PlayPickupAnimation(player);
	}
}
