using UnityEngine;
using System.Collections;

using ImpactType = ShootRaycastHit.ImpactType;

public class WeaponController
{
	private WeaponData   _data = null;
	private WeaponModel _model = null;
	private WeaponView   _view = null;

	// This gameObject in the scene
	private GameObject _obj = null;

	// getters
	public WeaponModel.State Status => _model.Status;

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

	public bool FireAt(Vector3 hitPoint, Vector3 hitNormal, ImpactType impact)
	{
		bool sucess = _model.Fire(out Vector3 offset);

		// Debug.Log($"Shoot : {sucess} : {_model.BulletAmount} : {_model.Status}");

		if (sucess == false)
			return false;

		// Instantiate on shoot particule effect
		ParticleSystem shootParticules = Object.Instantiate(_data.ShootParticules, Vector3.zero, Quaternion.identity, _view.BulletOrigin);
		shootParticules.transform.localPosition = Vector3.zero;
		shootParticules.transform.localRotation = Quaternion.identity;
		
		Vector3 direction = (_view.BulletOrigin.position - hitPoint).normalized;
		direction += offset; // It's the offset cause by the weapon precision

		// Make trail coroutine
		TrailRenderer bulletTrail = Object.Instantiate(_data.BulletTrail, _view.BulletOrigin.position, _view.BulletOrigin.rotation);

		// Run coroutine inside Weapon view
		_view.StartCoroutine(StartTrailing(bulletTrail, hitPoint, hitNormal, impact));

		return true;
	}

	public bool Reload(int bulletAmount)
	{
		return _model.StartReload(bulletAmount);
	}

	private IEnumerator StartTrailing(TrailRenderer trail, Vector3 point, Vector3 normal, ImpactType impact)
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

		if (impact == ImpactType.Wall)
		{
			Object.Instantiate(_data.ImpactParticules, point, Quaternion.LookRotation(normal));
		}

		Object.Destroy(trail.gameObject, trail.time);
	}
}
