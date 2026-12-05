using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Camera orbital;

	[Header("Zoom")]
	[SerializeField] private float zoomSpeed = 1f;
	[SerializeField, Min(0f)] private float minCameraDistance = 1f;
	[SerializeField, Min(0f)] private float maxCameraDistance = 20f;

	[Header("Rotation")]
	[SerializeField] private float rotateSpeed = 1f;
	[SerializeField] private float maxVerticalRotation = 80f;
	[SerializeField] private float minVerticalRotation = -80f;

	// rotation
	private float _yaw = 0f;
	private float _pitch = 0f;

	public float Yaw
	{
		get { return _yaw; }
	}

	public float Pitch
	{
		get { return _pitch; }
	}

	public float ZoomDistance
	{
		get { return -orbital.transform.localPosition.z; }
	}

	public Vector2 Forward2
	{
		get { return new Vector2(transform.forward.x, transform.forward.z).normalized; }
	}

	public void Zoom(float step)
	{
		Vector3 position = orbital.transform.localPosition;

		position.z += zoomSpeed * step * Time.deltaTime;

		float minDistance = -maxCameraDistance;
		float maxDistance = -minCameraDistance;

		position.z = Mathf.Clamp(position.z, minDistance, maxDistance);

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

		_pitch = Mathf.Clamp(_pitch, minVerticalRotation, maxVerticalRotation);

		transform.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
	}
}
