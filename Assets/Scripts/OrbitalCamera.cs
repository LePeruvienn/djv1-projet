using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
	[SerializeField] private Camera camera;
	[SerializeField] private float zoomSpeed;

	public void Zoom(float step)
	{
		Vector3 position = camera.transform.localPosition;

		position.z += zoomSpeed * step;

		// if (position.z > 0f) position.z = 0f;
		// if (position.z < -50f) position.z = -50f;

		camera.transform.localPosition = position;
	}

	public void Rotate(Quaternion rotation)
	{
		transform.rotation *= rotation * Time.deltaTime;
	}
}
