using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
	[SerializeField, Min(0f)] private float speed = 1f;

	private CharacterController _characterController = null;

	public float Speed
	{
		get { return speed; }
	}

	private void Awake()
	{
		_characterController = GetComponent<CharacterController>();

		if (_characterController == null)
			Debug.LogError("Failed to get CharacterController");
	}

	public void MoveFromOrbital(Vector2 input, OrbitalCamera camera)
	{
		Vector3 input3 = new Vector3(input.x, 0f, input.y);

		Vector3 motion = camera.transform.TransformDirection(input3);

		motion.y = 0f;

		_characterController.Move(motion * speed * Time.deltaTime);
	}
}
