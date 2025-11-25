using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class OOPEnemy : Character
{
    [Header("Enemy Settings")]
    public float moveSpeed = 2.5f;
    public int damage = 1;
    public float chaseRange = 5f;
    public float stopDistance = 1.1f;
    public float attackCooldown = 1.0f;

    [Header("Sprites")]
    public Sprite idleSprite;
    public Sprite attackSprite;

    [Header("Hit Effect")]
    public Color hitColor = Color.red;
    public float shakeDuration = 0.15f;
    public float shakeStrength = 0.1f;

    private float attackTimer;
    private OOPPlayer player;
    private SpriteRenderer sr;
    private bool isReady = false;
    private bool isHitFlashing = false;

    private IEnumerator Start()
    {
        // Wait until player and map exist
        yield return new WaitUntil(() =>
            FindFirstObjectByType<OOPPlayer>() != null &&
            FindFirstObjectByType<OOPMapGenerator>() != null);

        player = FindFirstObjectByType<OOPPlayer>();
        mapGenerator = FindFirstObjectByType<OOPMapGenerator>();
        sr = GetComponent<SpriteRenderer>();

        isReady = true;
    }

    private void Update()
    {
        if (!isReady || player == null || mapGenerator == null)
            return;

        attackTimer -= Time.deltaTime;

        float dist = Vector2.Distance(transform.position, player.transform.position);

        if (dist <= stopDistance)
        {
            TryAttack(player);
        }
        else if (dist <= chaseRange)
        {
            Vector2 dir = (player.transform.position - transform.position).normalized;
            TryMoveSmooth(dir);

            // Flip sprite
            if (dir.x < 0) sr.flipX = false;
            else if (dir.x > 0) sr.flipX = true;
        }
    }

    // ✅ Smooth movement that stops at walls
    private void TryMoveSmooth(Vector2 dir)
    {
        Vector3 nextPos = transform.position + (Vector3)(dir * moveSpeed * Time.deltaTime);

        // Get tile we are moving into
        int newX = Mathf.RoundToInt(nextPos.x);
        int newY = Mathf.RoundToInt(nextPos.y);

        // Ask map generator if there’s a wall there
        Identity target = mapGenerator.GetMapData(newX, newY);

        // If there’s a wall → cancel move
        if (target is OOPWall)
            return;

        // Otherwise move smoothly
        transform.position = nextPos;
    }

    private void TryAttack(OOPPlayer target)
    {
        if (attackTimer > 0f)
            return;

        attackTimer = attackCooldown;
        target.TakeDamage(damage);
        if (sr != null && attackSprite != null)
            StartCoroutine(AttackSpriteFlash());
    }

    private IEnumerator AttackSpriteFlash()
    {
        Sprite original = sr.sprite;
        sr.sprite = attackSprite;
        yield return new WaitForSeconds(0.25f);
        sr.sprite = idleSprite != null ? idleSprite : original;
    }

    public override bool Hit()
    {
        TakeDamage(1);
        StartCoroutine(HitEffect());
        return false;
    }

    private IEnumerator HitEffect()
    {
        if (isHitFlashing || sr == null) yield break;
        isHitFlashing = true;

        Color originalColor = sr.color;
        Vector3 basePos = transform.position;
        sr.color = hitColor;

        float timer = 0f;
        while (timer < shakeDuration)
        {
            timer += Time.deltaTime;
            Vector3 offset = (Vector3)Random.insideUnitCircle * shakeStrength;
            transform.position = basePos + offset;
            yield return null;
        }

        transform.position = basePos;
        sr.color = originalColor;
        isHitFlashing = false;
    }

    protected override void Die()
    {
        mapGenerator?.ClearObject(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
        Destroy(gameObject);
    }
}
