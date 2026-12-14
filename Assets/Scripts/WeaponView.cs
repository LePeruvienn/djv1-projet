using UnityEngine;

public class WeaponView : MonoBehaviour
{
	[SerializeField] private Transform bulletOrigin = null;

	// getters
	public Transform BulletOrigin => bulletOrigin;

	public bool PerformRaycast(out RaycastHit hit, LayerMask mask, float maxDistance = 100f,
	                                                               float minDistance = 0f)
	{
		Vector3 position = bulletOrigin.position;
		Vector3 forward  = bulletOrigin.forward;

		bool hitted = Physics.Raycast(position, forward, out hit, maxDistance, mask);

		// if not hit -> max distance, if hit -> min distance if needed.
		float distance = hitted ? Mathf.Max(hit.distance, minDistance) : maxDistance;

		Vector3 aimPoint = position + forward * distance;

		Debug.DrawRay(position, forward * distance, Color.red);

		hit.point = aimPoint;

		return hitted;
	}
}
