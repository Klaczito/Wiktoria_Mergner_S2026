using UnityEngine;

public class FireballShooter : MonoBehaviour
{
    public GameObject fireballPrefab;
    public float fireRate = 2.0f;
    public float projectileSpeed = 9f;
    public float range = 7f;

    private Transform player;
    private float nextFireTime = 0f;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null || fireballPrefab == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= range && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            ShootAtPlayer();
        }
    }

    void ShootAtPlayer()
    {
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        GameObject fb = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
        fb.SetActive(true);

        Rigidbody2D rb = fb.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = dir * projectileSpeed;
        }

        Destroy(fb, 3.5f);
    }
}