using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PlayerGlow))]
public class OOPPlayer : Character
{
    [Header("Movement")]
    public float moveCooldown = 0.15f;
    private float moveTimer;
    private Vector2 moveDir;
    private Camera mainCam;
    private SpriteRenderer sr;
    private PlayerGlow glow;

    [Header("Attack")]
    public GameObject projectilePrefab;
    public float attackCooldown = 0.3f;
    private float attackTimer;
    private Vector2 facingDir = Vector2.right;

    [Header("Hit Animation")]
    public Sprite idleSprite;
    public Sprite hitSprite;
    public float hitSpriteDuration = 0.25f;
    private bool isHitFlashing = false;

    [Header("Buff System")]
    private float buffTimer = 0f;
    private readonly List<Buff> activeBuffs = new();

    private ZoneGenerator currentZone;
    private bool justSpawned = true;
    private float spawnProtectionTime = 0.3f;

    private void Start()
    {
        mapGenerator ??= Object.FindFirstObjectByType<OOPMapGenerator>();
        mainCam = Camera.main;
        sr = GetComponent<SpriteRenderer>();
        glow = GetComponent<PlayerGlow>();
        UpdateCurrentZone();
        StartCoroutine(SpawnProtection());
    }

    private IEnumerator SpawnProtection()
    {
        justSpawned = true;
        yield return new WaitForSeconds(spawnProtectionTime);
        justSpawned = false;
    }

    private void Update()
    {
        moveTimer -= Time.deltaTime;
        attackTimer -= Time.deltaTime;

        // Movement
        if (moveTimer <= 0f && moveDir != Vector2.zero)
        {
            TryMove(moveDir);
            moveTimer = moveCooldown;
        }

        // 🔸 Mouse click shooting (no Rigidbody)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && attackTimer <= 0f)
        {
            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mouseWorld.z = 0;
            ShootAtClick(mouseWorld);
            attackTimer = attackCooldown;
        }

        UpdateBuffs();
        UpdateCamera();
        UpdateCurrentZone();
    }

    // --- Input for movement ---
    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        moveDir =
            input.y > 0.5f ? Vector2.up :
            input.y < -0.5f ? Vector2.down :
            input.x < -0.5f ? Vector2.left :
            input.x > 0.5f ? Vector2.right :
            Vector2.zero;

        UpdateFacingDirection(moveDir);
    }

    private void UpdateFacingDirection(Vector2 dir)
    {
        if (sr == null) return;

        if (dir.x < 0)
            sr.flipX = true;
        else if (dir.x > 0)
            sr.flipX = false;

        if (dir != Vector2.zero)
            facingDir = dir;
    }

    // --- Click shooting ---
    private void ShootAtClick(Vector3 targetPos)
    {
        if (projectilePrefab == null) return;

        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        var bullet = proj.GetComponent<OOPProjectile>();
        bullet.Init(targetPos, this);

        Debug.Log("💥 Player clicked and fired!");
    }

    // --- Movement logic ---
    private void TryMove(Vector2 dir)
    {
        if (mapGenerator == null) return;

        int newX = Mathf.RoundToInt(transform.position.x + dir.x);
        int newY = Mathf.RoundToInt(transform.position.y + dir.y);

        Identity target = mapGenerator.GetMapData(newX, newY);

        if (target == null)
        {
            MoveTo(new Vector3(newX, newY, 0));
            return;
        }

        if (target is OOPExit exit)
        {
            exit.WinGame();
            MoveTo(new Vector3(newX, newY, 0));
            return;
        }

        if (target is OOPWall wall)
        {
            if (wall.isOuterWall)
            {
                Debug.Log("Blocked by outer wall.");
                return;
            }

            if (CanBreakWalls())
            {
                Debug.Log("Wall broken.");
                Destroy(wall.gameObject);
                mapGenerator.ClearObject(newX, newY);
                MoveTo(new Vector3(newX, newY, 0));
                return;
            }

            Debug.Log("Inner wall blocks movement.");
            return;
        }

        if (target != null && target != this)
        {
            if (target.Hit())
            {
                MoveTo(new Vector3(newX, newY, 0));
                return;
            }
        }
    }

    private void MoveTo(Vector3 newPos)
    {
        mapGenerator?.ClearObject(positionX, positionY);

        positionX = Mathf.RoundToInt(newPos.x);
        positionY = Mathf.RoundToInt(newPos.y);
        transform.position = new Vector3(positionX, positionY, 0);

        mapGenerator?.RegisterObject(this, positionX, positionY);
    }

    // --- Buffs ---
    public override void ApplyEffect(Buff buff)
    {
        if (buff == null) return;
        activeBuffs.Add(buff);

        if (buff.effectName == "WallBreak")
        {
            canBreakWalls = true;
            buffTimer = buff.duration;

            if (glow != null)
                glow.StartGlow(Color.cyan, buff.duration);
        }
    }

    private void UpdateBuffs()
    {
        if (buffTimer > 0f)
        {
            buffTimer -= Time.deltaTime;
            if (buffTimer <= 0f)
            {
                canBreakWalls = false;
                activeBuffs.Clear();

                if (glow != null)
                    glow.StartGlow(sr.color, 0.1f);
            }
        }
    }

    private void UpdateCamera()
    {
        if (mainCam == null) return;
        Vector3 target = new(transform.position.x, transform.position.y, -10);
        mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, target, Time.deltaTime * 5);
    }

    private void UpdateCurrentZone()
    {
        ZoneGenerator[] zones = Object.FindObjectsByType<ZoneGenerator>(FindObjectsSortMode.None);

        foreach (var zone in zones)
        {
            Vector3 pos = zone.transform.position;
            if (transform.position.x >= pos.x && transform.position.x < pos.x + zone.width &&
                transform.position.y >= pos.y && transform.position.y < pos.y + zone.height)
            {
                currentZone = zone;
                return;
            }
        }
        currentZone = null;
    }

    // --- Hit / Damage ---
    public override bool Hit()
    {
        if (justSpawned) return false;

        Debug.Log("Player hit triggered");
        if (!isHitFlashing)
            StartCoroutine(HitSpriteFlash());

        TakeDamage(1);
        return false;
    }

    public override void TakeDamage(int damage)
    {
        if (justSpawned) return;

        base.TakeDamage(damage);
        if (!isHitFlashing)
            StartCoroutine(HitSpriteFlash());
    }

    private IEnumerator HitSpriteFlash()
    {
        if (sr == null) yield break;
        isHitFlashing = true;

        if (glow != null)
            glow.enabled = false;

        Sprite originalSprite = sr.sprite;

        if (hitSprite != null)
        {
            sr.sprite = hitSprite;
            yield return new WaitForSeconds(hitSpriteDuration);
        }
        else
        {
            Color originalColor = sr.color;
            sr.color = Color.red;
            yield return new WaitForSeconds(hitSpriteDuration);
            sr.color = originalColor;
        }

        sr.sprite = idleSprite != null ? idleSprite : originalSprite;

        if (glow != null)
            glow.enabled = true;

        isHitFlashing = false;
    }
}
