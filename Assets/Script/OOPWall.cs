using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class OOPWall : Identity
{
    [Header("Wall Settings")]
    public bool isOuterWall = false;

    private void Awake()
    {
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;
    }

    public override bool Hit()
    {
#if UNITY_2023_1_OR_NEWER
        OOPPlayer player = Object.FindFirstObjectByType<OOPPlayer>();
#else
        OOPPlayer player = Object.FindObjectOfType<OOPPlayer>();
#endif
        if (player == null) return false;

        if (isOuterWall)
        {
            Debug.Log("Hit outer wall: indestructible.");
            return false;
        }

        if (player.CanBreakWalls())
        {
            mapGenerator?.ClearObject(positionX, positionY);
            Destroy(gameObject);
            Debug.Log("Inner wall destroyed!");
            return true;
        }

        Debug.Log("Wall blocks player.");
        return false;
    }
}
