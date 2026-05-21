using UnityEngine;
using UnityEngine.InputSystem;

public class DevTeleportManager : MonoBehaviour
{
    public Transform player;
    public DevTeleport[] teleportPoints;

    private int currentIndex = 0;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.pageUpKey.wasPressedThisFrame)
        {
            TeleportToNext();
        }

        if (Keyboard.current.pageDownKey.wasPressedThisFrame)
        {
            TeleportToPrevious();
        }
    }

    private void TeleportToNext()
    {
        if (teleportPoints.Length == 0)
            return;

        currentIndex = (currentIndex + 1) % teleportPoints.Length;
        Teleport();
    }

    private void TeleportToPrevious()
    {
        if (teleportPoints.Length == 0)
            return;

        currentIndex--;
        if (currentIndex < 0)
            currentIndex = teleportPoints.Length - 1;

        Teleport();
    }

    private void Teleport()
    {
        player.position = teleportPoints[currentIndex].transform.position;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        Debug.Log($"[Teleport] {teleportPoints[currentIndex].pointName}");
    }
}
