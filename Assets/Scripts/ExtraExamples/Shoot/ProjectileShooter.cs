using UnityEngine;

public class ProjectileShooter : MonoBehaviour
{

    //How to Use (IMPORTANT - It is recommended to ensure you add the Projectile script on your projectile).

    //Create a projectile prefab(a small sphere or cube maybe?).
    //Add a Rigidbody to the prefab.
    //Add the ProjectileShooter script to your player.
    //Create an empty object as a SpawnPoint (in front of the player) and drag it in.
    //Press Space - projectile fires forward.

    public GameObject projectilePrefab;
    public Transform spawnPoint;
    public float projectileSpeed = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null || spawnPoint == null)
        {
            return;
        }

        GameObject p = Instantiate(projectilePrefab, spawnPoint.position, spawnPoint.rotation);
        Rigidbody rb = p.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = spawnPoint.right * projectileSpeed;
        }
    }
}
