using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public Transform player;

    [Range(0f, 0.5f)]
    public float verticalParallax = 0.2f;

    private float startPlayerY;
    private float startBackgroundY;

    void Start()
    {
        startPlayerY = player.position.y;
        startBackgroundY = transform.position.y;
    }

    void LateUpdate()
    {
        float playerDelta = player.position.y - startPlayerY;

        transform.position = new Vector3(
            transform.position.x,
            startBackgroundY + playerDelta * verticalParallax,
            transform.position.z
        );
    }
}
