using UnityEngine;

public interface ILivingEntity
{
	public bool TakeDamage(int damage, Vector3 hitPoint = default(Vector3), HitBox.AreaType hitArea = HitBox.AreaType.Unknown);
}
