using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CharacterAnimator))]
public class CharacterNavigation : MonoBehaviour
{
	// components
	private NavMeshAgent _navMeshAgent = null;
	private CharacterController _characterController = null;
	private CharacterAnimator _characterAnimator = null;

	// getters
	public Vector3 Velocity => _characterController.velocity;
	public float MoveSpeed => _navMeshAgent.speed;
	public float RotationSpeed => _navMeshAgent.angularSpeed;

	private void Awake()
	{
		_navMeshAgent = GetComponent<NavMeshAgent>();
		_characterController = GetComponent<CharacterController>();
		_characterAnimator = GetComponent<CharacterAnimator>();

		_navMeshAgent.destination = transform.position;

		_navMeshAgent.updatePosition = false;
		_navMeshAgent.updateRotation = false;
	}

	private void Update()
	{
		HandleMovement();
		HandleRotation();
		HandleAnimator();
	}

	private void HandleMovement()
	{
		Vector3 velocity = _navMeshAgent.desiredVelocity;
		velocity.y = 0f;

		_characterController.Move(velocity * Time.deltaTime);

		_navMeshAgent.nextPosition = transform.position;
	}

	private void HandleRotation()
	{
		Vector3 direction = _navMeshAgent.desiredVelocity;
		direction.y = 0f;

		if (direction.sqrMagnitude > 0f)
		{
			Quaternion targetRotation = Quaternion.LookRotation(direction);

			transform.rotation = Quaternion.RotateTowards(
				transform.rotation,
				targetRotation,
				RotationSpeed * Time.deltaTime
			);
		}
	}

	private void HandleAnimator()
	{
		Vector3 motion = Velocity.normalized;

		Vector3 forward = transform.forward;
		Vector3 right   = transform.right;

		float forwardness = Vector3.Dot(motion, forward);
		float rightness   = Vector3.Dot(motion, right);

		_characterAnimator.SetMoveAxis(rightness, forwardness);
		_characterAnimator.SetMoveSpeed(Velocity.magnitude / MoveSpeed);
	}

	public void SetDestination(Vector3 destination)
	{
		_navMeshAgent.SetDestination(destination);
	}
}
