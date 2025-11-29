using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private int size = 3;
    public GameManager gameManager;

    private void Start()
    {
        transform.localScale = 0.5f * size * Vector3.one;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        Vector2 direction = Random.insideUnitCircle.normalized;
        float spawnSpeed = Random.Range(4f - size, 5f - size);

        rb.AddForce(direction * spawnSpeed, ForceMode2D.Impulse);
        gameManager.asteroidCount++;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Bullet")) return;

        gameManager.asteroidCount--;
        gameManager.AddScore(1);
        Destroy(collision.gameObject);

        if (size > 1)
        {
            for (int i = 0; i < 2; i++)
            {
                Vector2 offsetDir = Random.insideUnitCircle.normalized;

                float offsetDist = 0.6f * size;

                Vector3 spawnPos = transform.position + (Vector3)(offsetDir * offsetDist);

                Asteroid newAsteroid = Instantiate(this, spawnPos, Quaternion.identity);
                newAsteroid.size = size - 1;
                newAsteroid.gameManager = gameManager;

                Rigidbody2D rb = newAsteroid.GetComponent<Rigidbody2D>();
                rb.AddForce(offsetDir * Random.Range(2f, 4f), ForceMode2D.Impulse);
            }
        }

        Destroy(gameObject);
    }
}
