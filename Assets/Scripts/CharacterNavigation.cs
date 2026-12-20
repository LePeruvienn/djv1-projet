using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(CharacterAnimator))]
public class CharacterNavigation : MonoBehaviour
{
	// components
	private NavMeshAgent _navMeshAgent = null;
	private CharacterController _characterController = null;
	private CharacterAnimator _characterAnimator = null;

	// getters
	public Vector3 Velocity => _navMeshAgent.velocity;

	// getter & setter
	public float Speed
	{
		get { return _navMeshAgent.speed; }
		set { _navMeshAgent.speed = value; }
	}

	public float AngularSpeed
	{
		get { return _navMeshAgent.angularSpeed; }
		set { _navMeshAgent.angularSpeed = value; }
	}

	public bool AgentEnabled
	{
		get { return _navMeshAgent.enabled; }
		set { _navMeshAgent.enabled = value; }
	}

	public bool IsStopped
	{
		get { return _navMeshAgent.isStopped; }
		set { _navMeshAgent.isStopped = value; }
	}

	private void Awake()
	{
		_navMeshAgent = GetComponent<NavMeshAgent>();
		_characterController = GetComponent<CharacterController>();
		_characterAnimator = GetComponent<CharacterAnimator>();

		_navMeshAgent.destination = transform.position;
	}

	private void Update()
	{
		if (AgentEnabled)
		{
			HandleAnimator();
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
		_characterAnimator.SetMoveSpeed(Velocity.magnitude / Speed);
	}

	public void SetDestination(Vector3 destination)
	{
		_navMeshAgent.SetDestination(destination);
	}
}
