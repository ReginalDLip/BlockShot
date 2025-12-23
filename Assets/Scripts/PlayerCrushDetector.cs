using UnityEngine;

public class PlayerCrushDetector : MonoBehaviour
{
    [Header("Settings")]
    public LayerMask crushLayers;   
    public float rayDistance = 0.55f; 
    
    [Header("Debug")]
    public bool showGizmos = true;

    void Update()
    {
        CheckCrush();
    }

    void CheckCrush()
    {
       
        bool hitLeft = Physics2D.Raycast(transform.position, Vector2.left, rayDistance, crushLayers);
        bool hitRight = Physics2D.Raycast(transform.position, Vector2.right, rayDistance, crushLayers);

        if (hitLeft && hitRight)
        {
            Die("Terjepit Horizontal!");
            return;
        }
        bool hitUp = Physics2D.Raycast(transform.position, Vector2.up, rayDistance, crushLayers);
        bool hitDown = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, crushLayers);

        if (hitUp && hitDown)
        {
            Die("Terjepit Vertikal!");
            return;
        }
    }

    void Die(string reason)
    {
        Debug.Log("GAME OVER: " + reason);
        
        if (GameManager.instance != null)
        {
            GameManager.instance.TriggerGameOver();
        }
        
       
        Destroy(gameObject);
        
        
    }
    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        Gizmos.color = Color.red;
        // Gambar garis Horizontal
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * rayDistance);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * rayDistance);
        
        // Gambar garis Vertikal
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * rayDistance);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * rayDistance);
    }
}