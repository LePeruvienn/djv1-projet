using UnityEngine;

public class Outline : MonoBehaviour
{
	private const string OutlineLayer = "Outlined"; // to change if needed

	private int _outlineLayer;

	private Renderer[] _renderers;
	private int[] _originalLayers;

	private void Awake()
	{
		_outlineLayer = LayerMask.NameToLayer(OutlineLayer);

		_renderers = GetComponentsInChildren<Renderer>(true);
		_originalLayers = new int[_renderers.Length];
	}

	private void OnEnable()
	{
		// Debug.Log($"OnEnable! {_renderers.Length}");

		for (int i = 0; i < _renderers.Length; i++)
		{
			_originalLayers[i] = _renderers[i].gameObject.layer;
			_renderers[i].gameObject.layer = _outlineLayer;
		}
	}

	private void OnDisable()
	{
		// Debug.Log($"OnDisable! {_renderers.Length}");

		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null)
				_renderers[i].gameObject.layer = _originalLayers[i];
		}
	}
}
