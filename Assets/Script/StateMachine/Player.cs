using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerStateMachine StateMachine {  get; private set; }
	
	public IdleState IdleState { get; private set; }
	
	public MoveState MoveState { get; private set; }	
	public Animator Anim { get; private set; }

	public PlayerInput Input { get; private set; }
	public Rigidbody2D RB{get; private set; }

	public Vector2 CurrentVelocity { get; private set; }
	public int FacingDirection { get; private set; }

	[SerializeField]
	private PlayerData playerData;

	private Vector2 workspace;

	private void Awake()
	{
		StateMachine = new PlayerStateMachine();
		IdleState = new IdleState(this,StateMachine,playerData,"idle");
		MoveState = new MoveState(this, StateMachine, playerData, "move");
		

	}

	private void Start()
	{
		Anim = GetComponent<Animator>();
		Input = GetComponent<PlayerInput>();
		RB = GetComponent<Rigidbody2D>();
		FacingDirection = 1;
		StateMachine.Initialize(IdleState);
		

	}

	private void Update()
	{
		CurrentVelocity = RB.linearVelocity;
		StateMachine.CurrentState.LogicUpdate();
	}
	private void FixedUpdate()
	{
		StateMachine.CurrentState.PhysicsUpdate();
	}
	public void SetVelocityx(float velocity)
	{
		workspace.Set(velocity, CurrentVelocity.y);
		RB.linearVelocity = workspace;
		CurrentVelocity = workspace;
	}
	public void CheckIfShouldFlip(float xInput)
	{
		if(xInput != 0 && xInput != FacingDirection)
		{
			Flip();
		}
	}
	private void Flip()
	{
		FacingDirection *=-1;
		transform.Rotate(0.0f, 180.0f, 0.0f);
	}
}
