using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;
    private bool isPlacedOnNavMesh = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Essential for 2D top-down
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        // Fallback: If player slot is empty, find by tag
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        // Safely snap Anako onto the nearest point of the NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 10.0f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
            isPlacedOnNavMesh = true;
        }
    }

    void Update()
    {
        if (isPlacedOnNavMesh && player != null && agent != null && agent.enabled)
        {
            agent.SetDestination(player.position);
        }
    }

    // Detects when Anako touches Chiikawa
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Checks if the object that touched Anako is the Player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Over! Anako caught Chiikawa!");
            
            // Hide player sprite so it looks like they were caught
            other.gameObject.SetActive(false); 

            // Stop Anako's movement
            if (agent != null)
            {
                agent.isStopped = true;
            }

            // Trigger the Game Over UI screen via our GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
            else
            {
                // Fallback just in case GameManager isn't initialized yet
                GameManager manager = Object.FindFirstObjectByType<GameManager>();
                if (manager != null)
                {
                    manager.TriggerGameOver();
                }
            }
        }
    }
}