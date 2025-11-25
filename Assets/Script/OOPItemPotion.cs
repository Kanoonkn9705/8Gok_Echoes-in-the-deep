using UnityEngine;


public class OOPItemPotion : Identity
{
    [Header("Potion Settings")]
    [SerializeField] private int healPoint = 3;
    [SerializeField] private float buffDuration = 2f;


    [Header("Potion Sprites")]
    [SerializeField] private Sprite healSprite;
    [SerializeField] private Sprite buffSprite;


    private SpriteRenderer sr;
    private bool isBuffPotion;


    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }


    private void Start()
    {
        mapGenerator ??= FindAnyObjectByType<OOPMapGenerator>();
        isBuffPotion = (Random.value >= 0.7f);
        sr.sprite = isBuffPotion ? buffSprite : healSprite;


        mapGenerator?.RegisterObject(this, positionX, positionY);
    }


    public override bool Hit()
    {
        if (mapGenerator == null) return false;


        var player = FindAnyObjectByType<OOPPlayer>();
        if (player == null) return false;


        if (isBuffPotion)
        {
            Buff buff = new Buff("WallBreak", buffDuration, 0, true);
            player.ApplyEffect(buff);
        }
        else
        {
            player.Heal(healPoint);
        }


        mapGenerator.ClearObject(positionX, positionY);
        Destroy(gameObject);
        return true;
    }


    private void Update()
    {
        transform.Rotate(0, 0, 40 * Time.deltaTime);
    }
}