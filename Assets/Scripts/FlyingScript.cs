using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    
    public float flapStrength = 5f;
    private Rigidbody2D rb;
    public GameObject gameOverScreen;
    

    void Start()
    {
       rb = GetComponent<Rigidbody2D>();  
       gameOverScreen.SetActive(false);
       Time.timeScale = 1f;
    }

    void Update()
    {
         if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapStrength);
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
           gameOverScreen.SetActive(true);
           Time.timeScale = 0f;
    }
}
