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

	private CharacterController _characterController = null;

	public float Speed
	{
		get { return moveSpeed; }
	}

	private void Awake()
	{
		_characterController = GetComponent<CharacterController>();

		if (_characterController == null)
			Debug.LogError("Failed to get CharacterController");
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
		Vector3 motion = camera.transform.TransformDirection(input.x, 0f, input.y);
		Vector2 moveDir = new Vector2(motion.x, motion.z);

		// Handle position
		MoveTowards(moveDir);

		// Handle rotation
		switch(rotationMode)
		{
			case RotationMode.FromInput:
				RotateTowards(moveDir);
				break;

			case RotationMode.FromCamera:
				if (moveDir != Vector2.zero)
					RotateTowards(camera.Forward2);
				break;
		}
	}
}
