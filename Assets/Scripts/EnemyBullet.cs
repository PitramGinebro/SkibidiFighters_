using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 6f;
    public float lifeTime = 5f;

    private Vector3 direction;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    // 👇 ESTE MÉTODO ES EL IMPORTANTE
    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;
    }
}