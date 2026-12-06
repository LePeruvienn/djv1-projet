using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
	enum RotationMode
	{
		FromInput,
		FromCamera,
	};

	[Header("Speed")]
	[SerializeField, Min(0f)] private float moveSpeed = 1f;
	[SerializeField, Min(0f)] private float rotateSpeed = 1f;

	[Header("Rotation")]
	[SerializeField] private RotationMode rotationMode = RotationMode.FromInput;

	// Components
	private CharacterController _characterController = null;
	private PlayerAnimator _playerAnimator = null;

	public float Speed
	{
		get { return moveSpeed; }
	}

	private void Awake()
	{
		_characterController = GetComponent<CharacterController>();

		if (_characterController == null)
			Debug.LogError("Failed to get CharacterController");

		_playerAnimator = GetComponent<PlayerAnimator>();

		if (_playerAnimator == null)
			Debug.LogError("Failed to get PlayerAnimator");
	}

	private void RotateTowards(Vector2 dir)
	{
		float delta = rotateSpeed * Time.deltaTime;
		Vector3 dir3 = new Vector3(dir.x, 0f, dir.y);

		Vector3 newDirection = Vector3.RotateTowards(transform.forward, dir3, delta, 0.0f);

		transform.rotation = Quaternion.LookRotation(newDirection);
	}

	private void MoveTowards(Vector2 dir)
	{
		Vector3 dir3 = new Vector3(dir.x, 0f, dir.y);
		_characterController.Move(dir3 * moveSpeed * Time.deltaTime);
	}

	public void MoveFromOrbital(Vector2 input, OrbitalCamera camera)
	{
		Vector3 desired = camera.GetMoveDirection(input);

		Vector2 moveDir = new Vector2(desired.x, desired.z);

		// Handle position
		MoveTowards(moveDir);

		// Handle rotation
		switch(rotationMode)
		{
			case RotationMode.FromInput:
				RotateTowards(moveDir);
				float moveStep = Mathf.Clamp01(moveDir.magnitude); // expensive ???
				_playerAnimator.SetMoveAxis(0f, moveStep);
				break;

			case RotationMode.FromCamera:
				Vector3 cameraForward = camera.PlanarForward;
				if (moveDir != Vector2.zero) // only rotate when input
					RotateTowards(new Vector2(cameraForward.x, cameraForward.z));
				_playerAnimator.SetMoveAxis(input.x, input.y);
				break;
		}
	}
}
