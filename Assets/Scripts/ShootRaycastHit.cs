using UnityEngine;

public class ShootRaycastHit
{
	public enum ImpactType
	{
		None,
		Wall,
		Entity
	}

	private Vector3 _point = Vector3.zero;
	private Vector3 _normal = Vector3.zero;

	private Transform _transform = null;
	private GameObject _object = null;
	private Collider _collider = null;

	private ImpactType _impact = ImpactType.None;

	private HitBox _hitbox = null;

	private EnemyController _enemy = null;

	// getters
	public Vector3 Point => _point;
	public Vector3 Normal => _normal;
	public Transform Transform => _transform;
	public GameObject Object => _object;
	public Collider Collider => _collider;
	public ImpactType Impact => _impact;
	public HitBox HitBox => _hitbox;
	public EnemyController Enemy => _enemy;

	public bool HaveImpact => _impact != ImpactType.None;

	public void UpdateValues(RaycastHit hit, bool haveImpact,
	                          LayerMask entityMask, LayerMask wallMask)
	{
		_point = hit.point;
		_normal = hit.normal;
	
		_transform = hit.transform;
		_collider = hit.collider;

		if(_transform != null)
		{
			_object = _transform.gameObject;

			if(haveImpact && _object.layer == wallMask)
				_impact = ImpactType.Wall;
		}

		if (_collider == null)
			return;

		_hitbox = _collider.GetComponent<HitBox>();

		if (_hitbox == null || _hitbox.Parent == null)
			return;

		_enemy = _hitbox.Parent.GetComponent<EnemyController>();

		if (_enemy != null)
			_impact = ImpactType.Entity;
	}

	public ShootRaycastHit(RaycastHit hit, bool haveImpact,
	                       LayerMask entityMask, LayerMask wallMask)
	{
		UpdateValues(hit, haveImpact, entityMask, wallMask);
	}
}
