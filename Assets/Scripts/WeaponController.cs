using UnityEngine;
using System.Collections;

public class WeaponController
{
	private WeaponData   _data = null;
	private WeaponModel _model = null;
	private WeaponView   _view = null;

	// This gameObject in the scene
	private GameObject _obj = null;

	// getters
	public WeaponModel.State Status => _model.Status;
	public WeaponModel Model => _model;

	public WeaponController(WeaponData data, Transform origin)
	{
		_data = data;

		_model = new WeaponModel(data);

		_obj = Object.Instantiate(data.Prefab.gameObject, Vector3.zero, Quaternion.identity, origin);
		_obj.transform.localPosition = Vector3.zero;
		_obj.transform.localRotation = Quaternion.identity;

		_view = _obj.GetComponent<WeaponView>();

	}

	public void UpdateCooldowns(float deltaTime)
	{
		_model.UpdateCooldowns(deltaTime);
	}

	public void Destroy()
	{
		_view = null;
		_model = null;

		if (_obj != null)
		{
			Object.Destroy(_obj);
			_obj = null;
		}
	}

	private bool TryApplyDamage(RaycastHit hit, out bool isDead)
	{
		isDead = false;

		if (hit.collider == null)
			return false;

		HitBox hitbox = hit.collider.GetComponent<HitBox>();

		Debug.Log($"hitBox: {hitbox}");

		if (hitbox == null)
			return false;

		if (hitbox.Parent == null)
		{
			Debug.LogError($"{hitbox} HitBox does not have parent!!");
			return false;
		}

		ILivingEntity entity = hitbox.Parent.GetComponent<ILivingEntity>();
		
		Debug.Log($"Entity: {entity}");

		isDead = entity.TakeDamage(_model.Data.Damage, hit.point, hitbox.Area);
		
		return true;
	}

	private void PlayShootEffects(Vector3 point, Vector3 normal, Vector3 shootOffset, bool playImpact)
	{
		// Instantiate on shoot particule effect
		ParticleSystem shootParticules = Object.Instantiate(_data.ShootParticules, Vector3.zero, Quaternion.identity, _view.BulletOrigin);
		shootParticules.transform.localPosition = Vector3.zero;
		shootParticules.transform.localRotation = Quaternion.identity;
		
		Vector3 direction = (_view.BulletOrigin.position - point).normalized;
		direction += shootOffset; // It's the offset cause by the weapon precision

		// Make trail coroutine
		TrailRenderer bulletTrail = Object.Instantiate(_data.BulletTrail, _view.BulletOrigin.position, _view.BulletOrigin.rotation);

		// Run coroutine inside Weapon view
		_view.StartCoroutine(StartTrailing(bulletTrail, point, normal, playImpact));
	}

	public bool Fire(LayerMask hitmask)
	{
		bool sucess = _model.Fire(out Vector3 shootOffset);

		// if model does not les us fire a bullet we stop.
		if (sucess == false)
			return false;

		// If we can we make raycast
		bool hitted = _view.PerformRaycast(out RaycastHit hit, hitmask);

		bool damageApplied = TryApplyDamage(hit, out bool isDead);

		bool playImpact = !damageApplied && hitted;

		PlayShootEffects(hit.point, hit.normal, shootOffset, playImpact);

		return true;
	}

	public bool Reload(int bulletAmount)
	{
		return _model.StartReload(bulletAmount);
	}

	private IEnumerator StartTrailing(TrailRenderer trail, Vector3 point, Vector3 normal, bool playImpact)
	{
		Vector3 startPosition = trail.transform.position;
		float distance = Vector3.Distance(trail.transform.position, point);
		float remainingDistance = distance;

		while(remainingDistance > 0)
		{
			trail.transform.position = Vector3.Lerp(startPosition, point, 1 - (remainingDistance / distance));
			remainingDistance -= _data.BulletSpeed * Time.deltaTime;

			// wait next frame
			yield return null;
		}

		trail.transform.position = point;

		if (playImpact)
		{
			Object.Instantiate(_data.ImpactParticules, point, Quaternion.LookRotation(normal));
		}

		Object.Destroy(trail.gameObject, trail.time);
	}
}
