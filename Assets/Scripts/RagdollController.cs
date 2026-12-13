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

		foreach(GameObject joint in joints)
		{
			Rigidbody rb = joint.GetComponent<Rigidbody>();

			if (rb == null)
				continue;

			rb.isKinematic = isKinematic;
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
