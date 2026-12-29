using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
	[Header("Config")]
	[SerializeField] private LayerMask layer;
	[SerializeField, Min(0f)] private float distance = 2f;

	[Header("References")]
	[SerializeField] private OrbitalCamera orbital;

	private void OnDrawGizmos()
	{
		Vector3 position = orbital.transform.position;
		Vector3 forward = orbital.transform.forward;

		Debug.DrawRay(position, forward * distance, Color.red);
	}

	public void TryInteract()
	{
		bool hitted = orbital.PerformRaycast(out RaycastHit hit, layer, distance); // THIS IS BAD !! TO CHANGE

		if (hitted == false)
			return;

		Debug.Log("Interact Hitted!");

		IInteractable interactable = hit.transform.GetComponent<IInteractable>();

		if (interactable == null)
			return;

		interactable.Interact();
	}
}
