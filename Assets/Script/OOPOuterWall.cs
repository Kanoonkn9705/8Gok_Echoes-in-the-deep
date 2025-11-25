using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class OOPOuterWall : Identity
{
    private void Awake()
    {
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;
    }

    public override bool Hit()
    {
        Debug.Log("Hit outer wall: indestructible.");
        return false;
    }
}
