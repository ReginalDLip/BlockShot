using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    public int health = 1;

    public void TakeDamage(int damage)
    {
         health -= damage;

        if (GetComponent<SpriteRenderer>() != null)
             GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, (float)health/3f);

        if (health <= 0)
        {
            Destroy(gameObject); 
        }
    }
}
