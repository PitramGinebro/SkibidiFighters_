using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float fireRate = 0.2f;
    private float nextFireTime;

    public int maxHealth = 3;
    private int currentHealth;

    private bool invulnerable = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        Move();
        Shoot();
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 dir = new Vector3(x, y, 0f).normalized;
        transform.position += dir * speed * Time.deltaTime;
    }

    void Shoot()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }

    // 💥 COLISIONES (bala enemiga + enemigo)
    void OnTriggerEnter2D(Collider2D other)
    {
        // Bala enemiga
        if (other.CompareTag("EnemyBullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }

        // Contacto directo con enemigo
        if (other.GetComponent<Enemy>() != null)
        {
            TakeDamage(1);
        }
    }

    void TakeDamage(int damage)
    {
        if (invulnerable) return;

        currentHealth -= damage;
        Debug.Log("Player HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            RestartGame();
        }
        else
        {
            StartCoroutine(Invulnerability());
        }
    }

    System.Collections.IEnumerator Invulnerability()
    {
        invulnerable = true;

        // pequeño feedback visual opcional
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = Color.red;

        yield return new WaitForSeconds(1f);

        if (sr != null)
            sr.color = Color.white;

        invulnerable = false;
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}