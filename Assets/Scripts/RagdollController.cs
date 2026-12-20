using UnityEngine;

public class RagdollController : MonoBehaviour
{
	[Header("List of all rigids bodies")]
	[SerializeField] private GameObject[] joints;

	// internals
	private bool _enabled = false; // disabled by default

	// getters & setter
	public bool Enabled
	{
		get { return _enabled; }
		set { SetEnabled(value); }
	}

	private void Start()
	{
		SetEnabled(_enabled);
	}

	public void SetEnabled(bool value)
	{
		// disabled -> all kinematic
		// enabled -> all not kinematic
		bool isKinematic = !value;
		bool isTrigger = !value;

		foreach(GameObject joint in joints)
		{
			if (joint.TryGetComponent<Rigidbody>(out Rigidbody rb))
			{
				rb.isKinematic = isKinematic;
			}

			if (joint.TryGetComponent<Collider>(out Collider collider))
			{
				collider.isTrigger = isTrigger;
			}
		}

		_enabled = value;
	}

	public void Enable()
	{
		SetEnabled(true);
	}

	public void Disable()
	{
		SetEnabled(false);
	}
}
