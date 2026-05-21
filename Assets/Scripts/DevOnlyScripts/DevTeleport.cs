using UnityEngine;

public class DevTeleport : MonoBehaviour
{
    public string pointName = "Dev Teleport";

    private void OnDrawGizmos()
    {
        // Visualize in scene view
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1.5f);
    }
}
