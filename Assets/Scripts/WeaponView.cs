using UnityEngine;

public class WeaponView : MonoBehaviour
{
	[SerializeField] private Transform bulletOrigin = null;

	// getters
	public Transform BulletOrigin => bulletOrigin;
}
