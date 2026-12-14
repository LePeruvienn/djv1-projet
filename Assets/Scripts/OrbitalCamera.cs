using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
	public enum State
	{
		Default,
		Aiming
	}

	[Header("References")]
	[SerializeField] private Camera orbital;

	[Header("Zoom")]
	[SerializeField, Min(0f)] private float zoomSpeed = 1f;
	[SerializeField, Min(0f)] private float startDistance = 1f;
	[SerializeField, Min(0f)] private float minCameraDistance = 1f;
	[SerializeField, Min(0f)] private float maxCameraDistance = 20f;

	[Header("Rotation")]
	[SerializeField, Min(0f)] private float rotateSpeed = 1f;
	[SerializeField] private float maxVerticalRotation = 80f;
	[SerializeField] private float minVerticalRotation = -80f;

	[Header("Follow Target")]
	[SerializeField, Min(0f)] private float targetSmoothTime = 0.05f;
	[SerializeField, Range(-2f, 2f)] private float verticalOffset = 0f;

	[Header("Aiming Mode")]
	[SerializeField, Min(0f)] private float aimingSmoothTime = 0.05f;
	[SerializeField, Min(0f)] private float aimingDistance = 0f;
	[SerializeField] private Vector2 aimingOffset = Vector2.zero;

	// internals
	private float _yaw = 0f;
	private float _pitch = 0f;

	private float _distance = 0f;

	// target to follow
	private Transform _target = null;

	// camera status
	private State _state = State.Default;

	private Vector3 _targetDampVelocity = Vector3.zero;
	private Vector3 _offsetDampVelocity = Vector3.zero;

	private Vector2 _orbitalStartPos = Vector2.zero;

	// getters
	public float Yaw => _yaw;
	public float Pitch => _pitch;
	public float ZoomDistance => -orbital.transform.localPosition.z;

	public Vector3 PlanarForward => Quaternion.Euler(0f, _yaw, 0f) * Vector3.forward;
	public Vector3 PlanarRight => Quaternion.Euler(0f, _yaw, 0f) * Vector3.right;

	// special getters/setters
	public State Status
	{
		get { return _state; }
		set { _state = value; }
	}

	private void Start()
	{
		// Save orbital start pos (no Z it's zoom !)
		_orbitalStartPos.x = orbital.transform.localPosition.x;
		_orbitalStartPos.y = orbital.transform.localPosition.y;

		// set current zoom to start zoom
		_distance = startDistance;
	}

	private void Update()
	{
		MoveTowardsTarget();
		HandleCameraOffsetAndZoom();
	}

	private void HandleCameraOffsetAndZoom()
	{
		// applying horizontal offset to camera
		Vector3 start = orbital.transform.localPosition;
		Vector3 target = start;

		switch(_state)
		{
			case State.Default:
				target.x = _orbitalStartPos.x;
				target.y = _orbitalStartPos.y;
				target.z = -_distance;
				break;

			case State.Aiming:
				target.x = aimingOffset.x;
				target.y = aimingOffset.y;
				target.z = -aimingDistance;
				break;
		}

		orbital.transform.localPosition = Vector3.SmoothDamp(start, target, ref _offsetDampVelocity, aimingSmoothTime);
	}

	private void MoveTowardsTarget()
	{
		if(_target == null)
			return;
	
		Vector3 target = _target.transform.position;
		target.y += verticalOffset;

		// moving camera origin
		transform.position = Vector3.SmoothDamp(transform.position, target, ref _targetDampVelocity, targetSmoothTime);
	}

	public void SetTarget(Transform target)
	{
		if (target == null)
		{
			Debug.LogError("Tried to set a null Transform for OrbitalCamera target.");
			return;
		}

		_target = target;
	}

	public void Zoom(float step)
	{
		// when we zoom in we want less distance
		_distance -= zoomSpeed * step * Time.deltaTime;

		_distance = Mathf.Clamp(_distance, minCameraDistance, maxCameraDistance);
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

	public Vector3 GetMoveDirection(Vector2 input)
	{
		Vector3 dir = PlanarForward * input.y + PlanarRight * input.x;
		return Vector3.ClampMagnitude(dir, 1f);
	}

	public bool PerformRaycast(out RaycastHit hit, LayerMask mask, float maxDistance = 100f,
	                                                               float minDistance = 0f)
	{
		Vector3 position = orbital.transform.position;
		Vector3 forward = orbital.transform.forward;

		bool hitted = Physics.Raycast(position, forward, out hit, maxDistance, mask);

		// if not hit -> max distance, if hit -> min distance if needed.
		float distance = hitted ? Mathf.Max(hit.distance, minDistance) : maxDistance;

		Vector3 aimPoint = position + forward * distance;

		Debug.DrawRay(position, forward * distance, Color.yellow);

		hit.point = aimPoint;

		return hitted;
	}
}
