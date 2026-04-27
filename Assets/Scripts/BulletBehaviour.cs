using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] float destroyAfter;
    [HideInInspector] public Transform respawnPoint;
    void Start()
    {
        Destroy(gameObject, destroyAfter);
    }

    void Update()
    {
        transform.Translate(Vector2.left * Time.deltaTime * moveSpeed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.position = respawnPoint.position;
        }
    }
}
