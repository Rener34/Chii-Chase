using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
	public float moveSpeed = 5f;
	private Rigidbody2D rb;
	private Vector2 movement;

	void Start()
	{
		rb = GetComponent<Rigidbody2D>();
	}

	void Update()
	{
		//capture arrow keys or WASD inputs
		movement.x = Input.GetAxisRaw("Horizontal");
		movement.y = Input.GetAxisRaw("Vertical");

		//Normalize movement vector or diagonal speed isn't faster
		movement = movement.normalized;
	}

	void FixedUpdate()
	{
		//Move physics body smoothly
		rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
	}
}