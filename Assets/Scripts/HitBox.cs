using UnityEngine;

public class HitBox : MonoBehaviour
{
	public enum AreaType
	{
		Head,
		ShoudlerLeft,
		ShoudlerRight,
		Chest,
		Stomach,

		Unknown
	}

	[SerializeField] private AreaType _area;

	public AreaType Area => _area;
}
