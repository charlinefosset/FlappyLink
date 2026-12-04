using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    


public float moveSpeed = 2f;
    void Start()
    {
        
    }

    void Update()
    {
       transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

       if(transform.position.x <= -13f)
       {
          Destroy(gameObject);  
       }

    }
}
