using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
	public enum RotationMode
	{
		FromInput,
		FromCamera,
	};

	[Header("Speed")]
	[SerializeField, Min(0f)] private float walkSpeed = 1.5f;
	[SerializeField, Min(0f)] private float runSpeed = 3;
	[SerializeField, Min(0f)] private float rotateSpeed = 5f;
	[SerializeField, Min(0f)] private float quickRotateSpeed = 10f;

	[Header("Acceleration / Deceleration")]
	[SerializeField, Min(0f)] private float acceleration = 20f;
	[SerializeField, Min(0f)] private float deceleration = 30f;

	[Header("Rotation")]
	[SerializeField] private RotationMode rotationMode = RotationMode.FromInput;

	// Components
	private CharacterController _characterController = null;
	private CharacterAnimator _playerAnimator = null;

	// Internals
	private Vector2 _currentVelocity = Vector2.zero;
	private bool _quickRotateSpeedEnabled = false;

	// Getters
	public float WalkSpeed => walkSpeed;
	public float RunSpeed => runSpeed;
	public float Acceleration => acceleration;
	public float RotateSpeed => rotateSpeed;
	public float QuickRotateSpeed => rotateSpeed;

	// get & set
	public bool QuickRotateSpeedEnabled
	{
		get { return _quickRotateSpeedEnabled; }
		set { _quickRotateSpeedEnabled = value; }
	}

	private void Awake()
	{
		_characterController = GetComponent<CharacterController>();

		if (_characterController == null)
			Debug.LogError("Failed to get CharacterController");

		_playerAnimator = GetComponent<CharacterAnimator>();

		if (_playerAnimator == null)
			Debug.LogError("Failed to get PlayerAnimator");
	}

	// Helper to control only X & Z
	private void CharacterControllerMove(Vector2 motion)
	{
		Vector3 motion3 = new Vector3(motion.x, 0f, motion.y);
		_characterController.Move(motion3);
	}

	private void RotateTowards(Vector2 dir)
	{
		float currentRotateSpeed = _quickRotateSpeedEnabled ? quickRotateSpeed : rotateSpeed;

		float delta = currentRotateSpeed * Time.deltaTime;
		Vector3 dir3 = new Vector3(dir.x, 0f, dir.y);

		Vector3 newDirection = Vector3.RotateTowards(transform.forward, dir3, delta, 0.0f);

		transform.rotation = Quaternion.LookRotation(newDirection);
	}

	private void MoveTowards(Vector2 dir, bool isSprinting)
	{
		float targetSpeed = isSprinting ? runSpeed : walkSpeed;

		Vector2 targetVelocity = dir * targetSpeed;

		// handle acceleration & deceleration
		float rate = dir.sqrMagnitude > 0f ? acceleration : deceleration;

		_currentVelocity = Vector2.MoveTowards(_currentVelocity, targetVelocity, rate * Time.deltaTime);

		// Updating animator speed
		_playerAnimator.SetMoveSpeed(_currentVelocity.magnitude / runSpeed);

		CharacterControllerMove(_currentVelocity * Time.deltaTime);
	}

	public void MoveFromOrbital(Vector2 input, OrbitalCamera camera, bool isSprinting)
	{
		Vector3 desired = camera.GetMoveDirection(input);

		Vector2 moveDir = new Vector2(desired.x, desired.z);

		// Handle position
		MoveTowards(moveDir, isSprinting);

		// Handle rotation
		switch(rotationMode)
		{
			case RotationMode.FromInput:
				RotateTowards(moveDir);
				float moveStep = Mathf.Clamp01(moveDir.magnitude); // expensive ???

				// animator move axis, we are always moving forward/backwards
				_playerAnimator.SetMoveAxis(0f, moveStep); // may be bad
				break;

			case RotationMode.FromCamera:

				// Always looking in camera direction
				Vector3 cameraForward = camera.PlanarForward;
				RotateTowards(new Vector2(cameraForward.x, cameraForward.z));

				// Animator move axis depedends on input
				_playerAnimator.SetMoveAxis(input.x, input.y);
				break;
		}
	}

	public void SetRotationMode(RotationMode mode)
	{
		rotationMode = mode;
	}
}
