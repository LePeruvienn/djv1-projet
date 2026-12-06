using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Camera orbital;

	[Header("Zoom")]
	[SerializeField, Min(0f)] private float zoomSpeed = 1f;
	[SerializeField, Min(0f)] private float minCameraDistance = 1f;
	[SerializeField, Min(0f)] private float maxCameraDistance = 20f;

	[Header("Rotation")]
	[SerializeField, Min(0f)] private float rotateSpeed = 1f;
	[SerializeField] private float maxVerticalRotation = 80f;
	[SerializeField] private float minVerticalRotation = -80f;

	[Header("Follow Target")]
	[SerializeField, Min(0f)] private float smoothTime = 0.05f;
	[SerializeField, Range(-2f, 2f)] private float targetVerticalOffset = 0f;

	// rotation
	private float _yaw = 0f;
	private float _pitch = 0f;

	// target to follow
	private Transform _target = null;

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

	private void Update()
	{
		MoveTowardsTarget();
	}

	private void MoveTowardsTarget()
	{
		if(_target == null)
			return;
	
		Vector3 velocity = Vector3.zero;

		Vector3 target = _target.transform.position;
		target.y += targetVerticalOffset;

		transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, smoothTime);
	}

	public void SetTarget(Transform target)
	{
		_target = target;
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
		_pitch += -rotation.y * Time.deltaTime * rotateSpeed;

		_pitch = Mathf.Clamp(_pitch, minVerticalRotation, maxVerticalRotation);

		transform.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
	}
}
