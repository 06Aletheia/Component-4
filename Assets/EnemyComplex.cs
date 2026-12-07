using System.Numerics;
using UnityEngine;

public class EnemyComplex : MonoBehaviour
{
    public Transform[] waypoints;

    public float speed = 3f;
    public float detectionRange = 10f;
    // Enemy detection range.
    private int CurrentWaypointIndex = 0;
    // List of waypoints.

    private Rigidbody rb;
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player");
        // defines what object is the player & gets the rigidbody component upon start.

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (PlayerInRange())
        {
            ChasePlayer();
            // If the player is in range, call the chase function.
        }
        else
        {
            Patrol();  
            // Otherwise call the patrol routine.
        }
    }

    void Patrol()
    {
        if (waypoints.Length == 0) return;

        Transform targetWaypoint = waypoints[CurrentWaypointIndex];
        UnityEngine.Vector3 direction = (targetWaypoint.position - transform.position).normalized;

        rb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);

        if (UnityEngine.Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            CurrentWaypointIndex = (CurrentWaypointIndex + 1) % waypoints.Length;
        }
    }
    // Makes enemy target a waypoint within a list, moves enemy to said waypoint and increments the new target waypoint to the next one in the list.

    bool PlayerInRange()
    {
        return UnityEngine.Vector3.Distance(transform.position, player.transform.position) <= detectionRange;
    }
    // Calculates the distance between the detection range and player range.

    void ChasePlayer()
    {
        UnityEngine.Vector3 direction = (player.transform.position - transform.position).normalized;
        rb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);
    }
    // Uses the player's current position as the target position for movement.
}
// Derived and taken from https://www.youtube.com/watch?v=9dXFPvYCeaI