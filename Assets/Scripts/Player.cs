using UnityEngine;

public class Player : MonoBehaviour
{
    public float ship_accel = 5f;
    public float ship_max_veloc = 5f;
    public float ship_rotat_speed = 180f;
    public float bulletSpeed = 8f;

    private Rigidbody2D rb;
    private bool is_alive = true;
    private bool is_accel = false;


    //[Header("References")]
    public Transform bulletSpawn;
    public Rigidbody2D bullerPrefab;
    public GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (is_alive)
        {
            is_accel = Input.GetKey(KeyCode.UpArrow);
            Rotation();
            Shooting();
        }
    }

    private void FixedUpdate()
    {
        if (is_alive && is_accel)
        {
            rb.AddForce(transform.up * ship_accel);
            rb.velocity = Vector2.ClampMagnitude(rb.velocity, ship_max_veloc);
        }
    }

    private void Rotation()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(0, 0, ship_rotat_speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(0, 0, -ship_rotat_speed * Time.deltaTime);
        }
    }
    private void Shooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Rigidbody2D bullet = Instantiate(bullerPrefab, bulletSpawn.position, Quaternion.identity);
            //inherit velocity only in forward direction
            Vector2 shipVeloc = rb.velocity;
            Vector2 shipDirection = transform.up;
            float shipSpeed = Vector2.Dot(shipVeloc, shipDirection);

            //dont inherit if opposite
            if(shipSpeed < 0)
            {
                shipSpeed = 0;
            }
            bullet.velocity = shipDirection * shipSpeed;



            //add bullet in direction which player faces
            bullet.AddForce(bulletSpeed * transform.up, ForceMode2D.Impulse);

        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroids"))
        {
            is_alive = false;

            // Restart game after delay.
            gameManager.GameOver();

            // Destroy the player.
            Destroy(gameObject);
        }
    }
}
