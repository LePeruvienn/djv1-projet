using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	private PlayerInputs _inputs = null;

	private InputAction _jumpAction = null;
	private InputAction _lookAction = null;
	private InputAction _moveAction = null;

	protected void Start()
	{
		_inputs = new PlayerInputs();

		if (_inputs == null)
		{
			Debug.LogError("Failed to construct PlayerInputs instance.");
			return;
		}

		_jumpAction = _inputs.Player.Jump;
		_lookAction = _inputs.Player.Look;
		_moveAction = _inputs.Player.Move;
	}

	protected void Update()
	{

	}
}
