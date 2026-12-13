using UnityEngine;

[RequireComponent(typeof(Collider))]
public class HitBox : MonoBehaviour
{
	public enum AreaType
	{
		Unknown = 0,

		Head,
		ShoudlerLeft,
		ShoudlerRight,
		Chest,
		Stomach
	}

	[SerializeField] private AreaType area;
	[SerializeField] private GameObject parent;

	private Collider _collider;

	private void OnValidate()
	{
		if (parent == null)
		{
			Debug.LogWarning($"{gameObject} HitBox have no parent !");
		}
	}

	private void Awake()
	{
		_collider = GetComponent<Collider>();
	}

	public AreaType Area => area;
	public GameObject Parent => parent;
	public Collider Collider => _collider;
}
