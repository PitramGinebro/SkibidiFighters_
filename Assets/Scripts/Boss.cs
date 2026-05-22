using UnityEngine;

public class Boss : MonoBehaviour
{
    public float speedX = 3f;
    public int health = 50;

    public GameObject bulletPrefab;
    public float shootRate = 0.8f;

    private float nextShootTime;
    private float direction = 1f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Move();
        Shoot();
    }

    void Move()
    {
        // movimiento izquierda/derecha
        transform.position += Vector3.right * direction * speedX * Time.deltaTime;
        // límites pantalla
        if (transform.position.x > 6f)
            direction = -1f;

        if (transform.position.x < -6f)
            direction = 1f;
    }

    void Shoot()
    {
        if (player == null || bulletPrefab == null) return;

        if (Time.time >= nextShootTime)
        {
            nextShootTime = Time.time + shootRate;

            Vector3 dir = (player.position - transform.position).normalized;

            GameObject bullet = Instantiate(
                bulletPrefab,
                transform.position,
                Quaternion.identity
            );

            EnemyBullet eb = bullet.GetComponent<EnemyBullet>();

            if (eb != null)
            {
                eb.SetDirection(dir);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Boss HP: " + health);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}