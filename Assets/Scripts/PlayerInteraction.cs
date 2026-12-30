using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PlayerController))]
public class PlayerInteraction : MonoBehaviour
{
	[Header("Config")]
	[SerializeField] private LayerMask mask;
	[SerializeField] private Vector3 boxSize = new Vector3(2f, 1f, 2f);
	[SerializeField] private Vector3 boxCenter = new Vector3(0f, 0f, 0f);
	[SerializeField, Min(0f)] private float checkInterval = 0.5f;

	[Header("References")]
	[SerializeField] private OrbitalCamera orbital;

	private PlayerController _playerController = null;

	private Collider[] _hits = new Collider[16];
	private IInteractable _closest = null;

	private Coroutine _detectionCoroutine = null;

	// getters
	public IInteractable Closest => _closest;

	private Vector3 BoxWorldCenter => transform.position + transform.rotation * boxCenter;

	private void Awake()
	{
		_playerController = GetComponent<PlayerController>();
	}

	private void Start()
	{
		_detectionCoroutine = StartCoroutine(HandleInteracbleDetection());
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = _closest != null ? Color.green : Color.yellow;

		Gizmos.matrix = Matrix4x4.TRS(BoxWorldCenter, transform.rotation, Vector3.one);

		Gizmos.DrawWireCube(Vector3.zero, boxSize);
	}

	private bool IsInteractableActive(IInteractable interactable)
	{
		return (interactable is Component c && c != null && c.gameObject.activeInHierarchy);
	}

	public void TryInteract()
	{
		if (_closest == null)
			return;

		if(IsInteractableActive(_closest))
		{
			_closest.Interact(_playerController);
		}
		else
		{
			_closest = null;
			Debug.LogWarning("Failed to interact with cloest IInteractable.");
		}
	}

	private void DetectInteractables()
	{
		int count = Physics.OverlapBoxNonAlloc(BoxWorldCenter, boxSize * 0.5f, _hits, transform.rotation, mask);

		IInteractable newClosest = null;

		float closestDistance = float.MaxValue;

		for (int i = 0; i < count; ++i)
		{
			Collider hit = _hits[i];

			IInteractable interactable = hit.GetComponentInParent<IInteractable>();

			if (interactable == null)
				continue;

			float distance = (hit.transform.position - transform.position).sqrMagnitude;

			if (distance < closestDistance)
			{
				newClosest = interactable;
				closestDistance = distance;
			}
		}

		if (newClosest == _closest)
			return;

		if (_closest != null)
			_closest.SetHighlight(false);

		_closest = newClosest;

		if (_closest != null)
			_closest.SetHighlight(true);
	}

	IEnumerator HandleInteracbleDetection()
	{
		while(true)
		{
			yield return new WaitForSeconds(checkInterval);

			DetectInteractables();
		}
	}
}
