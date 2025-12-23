using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;  
    public float lifeTime = 5f; 
    public Rigidbody2D rb;

    void Start()
    {
        rb.linearVelocity = transform.right * speed;
      
        Destroy(gameObject, lifeTime);
    }
    void OnTriggerEnter2D(Collider2D hitInfo)
{
   
    if (hitInfo.CompareTag("Player")) return; 
  

    WeakPoint weakBox = hitInfo.GetComponent<WeakPoint>();
    if (weakBox != null)
    {
        weakBox.TakeDamage(1); 
        Destroy(gameObject);   
        return;
    }

    
    if (!hitInfo.isTrigger) 
    {
         Destroy(gameObject);
    }
}

  
}