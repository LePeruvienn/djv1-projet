using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
	[SerializeField] private string label = "Unkown Weapon";

	[Header("Weapon Prefab")]
	[SerializeField] private WeaponView view = null;
	[SerializeField] private PickableWeapon pickable = null;

	[Header("Statistics")]
	[SerializeField, Min(0)] private int damage = 1;
	[SerializeField, Min(1)] private int capacity = 10;
	[SerializeField, Range(0f, 1f)] private float accuracy = 0.80f;
	[SerializeField, Min(0f)] private float bulletSpeed = 100f;

	[Header("Cooldowns")]
	[SerializeField, Min(0)] private float reloadDuration = 2f;
	[SerializeField, Min(0.001f)] private float shootCooldown = 0.5f;
	[SerializeField] private bool holdToShoot = false;

	[Header("VFX")]
	[SerializeField] private ParticleSystem shootParticules = null;
	[SerializeField] private ParticleSystem impactParticules = null;
	[SerializeField] private TrailRenderer bulletTrail = null;

	// getters
	public string            Label => label;
	public WeaponView         View => view;
	public PickableWeapon Pickable => pickable;
	public int            Capacity => capacity;
	public int              Damage => damage;
	public float          Accuracy => accuracy;
	public float       BulletSpeed => bulletSpeed;
	public float    ReloadDuration => reloadDuration;
	public float     ShootCooldown => shootCooldown;
	public bool        HoldToShoot => holdToShoot;

	public ParticleSystem ShootParticules => shootParticules;
	public ParticleSystem ImpactParticules => impactParticules;
	public TrailRenderer BulletTrail => bulletTrail;

}
