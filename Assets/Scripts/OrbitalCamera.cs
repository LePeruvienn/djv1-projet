using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Camera orbital;

	[Header("Speed")]
	[SerializeField] private float zoomSpeed;
	[SerializeField] private float rotateSpeed;

	[Header("Clamp")]
	[SerializeField] private float maxVerticalRotation = 80f;
	[SerializeField] private float minVerticalRotation = -80f;

	private float _yaw = 0f;
	private float _pitch = 0f;

	public void Zoom(float step)
	{
		Vector3 position = orbital.transform.localPosition;

		position.z += zoomSpeed * step * Time.deltaTime;

		// if (position.z > 0f) position.z = 0f;
		// if (position.z < -50f) position.z = -50f;

		orbital.transform.localPosition = position;
	}

	public void Rotate(float x, float y)
	{
		Rotate(new Vector2(x, y));
	}

	public void Rotate(Vector2 rotation)
	{
		_yaw += rotation.x * Time.deltaTime * rotateSpeed;
		_pitch += rotation.y * Time.deltaTime * rotateSpeed;

		transform.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
	}
}
