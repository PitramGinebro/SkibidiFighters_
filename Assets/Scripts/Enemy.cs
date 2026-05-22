using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public int health = 3;

    public GameObject bulletPrefab;
    public float shootRate = 1.5f;

    private float nextShootTime;
    private Transform player;

    public float sideSpeed = 2f;
    public float noiseStrength = 1f;
    private float randomOffset;

    void Start()
    {
        randomOffset = Random.Range(0f, 100f);
        player = GameObject.FindGameObjectWithTag("Player").transform;
        transform.rotation = Quaternion.Euler(0f, 0f, 180f);

    }

    void Update()
    {
        Move();
        Shoot();
        CheckBounds();
    }

    void Move()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        float noise = (Mathf.PerlinNoise(Time.time + randomOffset, 0f) - 0.5f) * 2f;

        transform.Translate(Vector3.right * noise * sideSpeed * noiseStrength * Time.deltaTime);
    }

    void Shoot()
    {
        if (player == null) return;

        if (Time.time >= nextShootTime)
        {
            nextShootTime = Time.time + shootRate;

            Vector3 dir = (player.position - transform.position).normalized;

            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

            bullet.GetComponent<EnemyBullet>().SetDirection(dir);
        }
    }

    void CheckBounds()
    {
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}