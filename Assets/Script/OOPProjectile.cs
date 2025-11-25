using UnityEngine;

public class OOPProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 8f;
    public float lifetime = 2f;
    public int damage = 1;
    public float hitRadius = 0.7f; // how close it needs to be to count as a hit

    private Vector3 direction;
    private OOPPlayer owner;
    private float lifeTimer;

    public void Init(Vector3 targetPos, OOPPlayer player)
    {
        owner = player;
        direction = (targetPos - player.transform.position).normalized;
        lifeTimer = lifetime;
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
        lifeTimer -= Time.deltaTime;

        // ✅ Lifetime end
        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        // ✅ Manual hit detection (no physics)
        CheckEnemyHit();
    }

    private void CheckEnemyHit()
    {
        // Find all enemies in scene
        var enemies = Object.FindObjectsByType<OOPEnemy>(FindObjectsSortMode.None);

        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;

            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist <= hitRadius)
            {
                enemy.Hit();
                Debug.Log($"Projectile hit {enemy.name}!");
                Destroy(gameObject);
                return;
            }
        }
    }
}
