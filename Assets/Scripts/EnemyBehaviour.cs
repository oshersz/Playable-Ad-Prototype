using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float shootCD;
    [SerializeField] Transform respawnPoint;
    [SerializeField] Transform playerPos;
    private float shootTimer;

    void Update()
    {
        if (playerPos.position.x>transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }

        if (Time.time>shootTimer)
        {
            shootTimer = Time.time + shootCD;
            GameObject tempBullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
            tempBullet.GetComponent<BulletBehaviour>().respawnPoint = respawnPoint;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
