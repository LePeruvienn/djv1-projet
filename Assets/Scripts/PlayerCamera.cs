using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
	[SerializeField] private Camera orbital;
	[SerializeField] private float zoomSpeed;

	public void Zoom(float step)
	{
		Vector3 position = orbital.transform.localPosition;

		position.z += zoomSpeed * step;

		// if (position.z > 0f) position.z = 0f;
		// if (position.z < -50f) position.z = -50f;

		orbital.transform.localPosition = position;
	}

	public void Rotate(Quaternion rotation)
	{
	}
}
