using UnityEngine;

public class EnemyController : MonoBehaviour
{
	public Transform player;
	public float moveSpeed = 3.5f;
	private Rigidbody2D rb;

	void Start()
	{
		rb = GetComponent<Rigidbody2D>();

		//automatically find the player if not manually assigned in the inspector
		if (player == null)
		{
			GameObject playerObj = GameObject.FindWithTag("Player");
			if (playerObj != null)
			{
				player = playerObj.transform;
			}
		}
	}

	void FixedUpdate()
	{
		//Chase player if reference exists
		if (player != null)
		{
			//calculate direction to the player
			Vector2 direction = (player.position - transform.position).normalized;


			Vector2 targetVelocity = direction * moveSpeed;
			rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, 10f * Time.fixedDeltaTime);
		}
	}
}