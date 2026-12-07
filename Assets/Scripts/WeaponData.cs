using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "GameData/Weapon")]
public class WeaponData : ScriptableObject
{
	[SerializeField] private string label = "Unkown Weapon";

	[Header("Weapon Model")]
	[SerializeField] private GameObject prefab = null;

	[Header("Statistics")]
	[SerializeField, Min(0)] private int damage = 1;
	[SerializeField, Min(1)] private int capacity = 10;
	[SerializeField, Range(0f, 1f)] private float accuracy = 0.80f;

	[Header("Cooldowns")]
	[SerializeField, Min(0)] private float reloadDuration = 2f;
	[SerializeField, Min(0.001f)] private float shootCooldown = 0.5f;
	[SerializeField] private bool holdToShoot = false;

	// getters
	public string         Label => label;
	public GameObject    Prefab => prefab;
	public int         Capacity => capacity;
	public int           Damage => damage;
	public float       Accuracy => accuracy;
	public float ReloadDuration => reloadDuration;
	public float  ShootCooldown => shootCooldown;
	public bool     HoldToShoot => holdToShoot;
}
