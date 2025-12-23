using UnityEngine;

public class WallMover : MonoBehaviour
{
   
    public float speed = 5f; 
    public Vector3 moveDirection;

    void Start()
    {
       
        Destroy(gameObject, 15f); 
    }

    void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }
}