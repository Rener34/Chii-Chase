using UnityEngine;

public class RiverSlowdown : MonoBehaviour
{
    [Tooltip("0.5 means the player moves at 50% speed while in the river")]
    public float slowMultiplier = 0.5f;

    private float normalSpeed;
    private bool isSlowed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isSlowed)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                normalSpeed = player.moveSpeed;
                player.moveSpeed = normalSpeed * slowMultiplier;
                isSlowed = true;

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.PlayRiverSplash();
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isSlowed)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.moveSpeed = normalSpeed;
                isSlowed = false;
            }
        }
    }
}