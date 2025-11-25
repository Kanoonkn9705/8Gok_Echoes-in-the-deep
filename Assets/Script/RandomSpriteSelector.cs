using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RandomSpriteSelector : MonoBehaviour
{
    public Sprite[] possibleSprites;

    private void Start()
    {
        if (possibleSprites.Length == 0) return;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = possibleSprites[Random.Range(0, possibleSprites.Length)];
    }
}
