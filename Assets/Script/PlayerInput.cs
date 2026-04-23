using UnityEngine;

public class PlayerInput : MonoBehaviour
{

	public float MovementX { get; private set; }

	public bool JumpPressed { get; private set; }

	void Update()
	{
		MovementX = Input.GetAxisRaw("Horizontal");

		JumpPressed = Input.GetKeyDown(KeyCode.Space);
	}
}