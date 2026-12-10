using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class KillerController : MonoBehaviour
{
	[SerializeField] private Transform target = null;

	// components
	private NavMeshAgent _navMeshAgent = null;
	private CharacterAnimator _characterAnimator = null;

	// getters
	public Vector3 Velocity => _navMeshAgent.velocity;
	public float Speed => _navMeshAgent.speed;

	private void Awake()
	{
		_navMeshAgent = GetComponent<NavMeshAgent>();
		_characterAnimator = GetComponent<CharacterAnimator>();
	}

	private void Start()
	{
		_navMeshAgent.enabled = true;
	}

	private void Update()
	{
		if(target != null)
		{
			_navMeshAgent.SetDestination(target.position);
		}

		HandleAnimator();
	}

	private void HandleAnimator()
	{
		Vector3 motion = Velocity.normalized;

		Vector3 forward = transform.forward;
		Vector3 right   = transform.right;

		float forwardness = Vector3.Dot(motion, forward);
		float rightness   = Vector3.Dot(motion, right);

		Debug.Log($"motion: {motion} ; f:{forwardness}, r:{rightness}");

		_characterAnimator.SetMoveAxis(rightness, forwardness);
		_characterAnimator.SetMoveSpeed(Velocity.magnitude / Speed);
	}
}
