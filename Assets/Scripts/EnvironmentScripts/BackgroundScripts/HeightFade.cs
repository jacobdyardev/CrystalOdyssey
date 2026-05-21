using UnityEngine;

public class HeightFade : MonoBehaviour
{
    public Transform player;           // Player or camera target
    public SpriteRenderer sprite;

    [Header("Fade Settings")]
    public float startFadeY = 0f;       // Y where fading begins
    public float endFadeY = 100f;       // Y where fully invisible
    public float maxAlpha = 0.35f;      // Your current nice-looking alpha

    private void Awake()
    {
        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if (player == null || sprite == null) return;

        float y = player.position.y;

        float t = Mathf.InverseLerp(startFadeY, endFadeY, y);
        float alpha = Mathf.Lerp(maxAlpha, 0f, t);

        Color c = sprite.color;
        c.a = alpha;
        sprite.color = c;
    }
}
