using UnityEngine;

public class TornadoRocks : MonoBehaviour
{
    public GameObject[] debrisPrefabs;
    public Transform player; // so player position can be tracked

    public float spawningTime_rate = 7f;
    public float throwingForce_power = 20f;
    public float upwardForce = 8f;

    private float timer;
    private GameObject currentDebris;

    void Update()
    {
        // timer for spawning debree
        timer += Time.deltaTime;

        // only spawns if previous debree is gone
        if (timer >= spawningTime_rate && currentDebris == null)
        {
            ThrowDebris();
            timer = 0f;
        }
    }

    void ThrowDebris()
    {
        // randomly selects a tree or rock (never both)
        int randomDebris = Random.Range(0, debrisPrefabs.Length);
        Vector3 spawnPosition = transform.position + Vector3.up * 2f;
        currentDebris = Instantiate(debrisPrefabs[randomDebris], spawnPosition, Random.rotation);
        Rigidbody rb = currentDebris.GetComponent<Rigidbody>();

        // gets the player's current position
        Vector3 direction = player.position - spawnPosition;
        direction.y = 0f;
        direction = direction.normalized;

        // launches the debris towards the player
        rb.AddForce(direction * throwingForce_power+ Vector3.up * upwardForce, ForceMode.VelocityChange);
        // makes debris tumble in the air
        rb.AddTorque(Random.insideUnitSphere * 13f, ForceMode.VelocityChange);

        // removes debris after 5 seconds
        Destroy(currentDebris, 5f);
    }
}