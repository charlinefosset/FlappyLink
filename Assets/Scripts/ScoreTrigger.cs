using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
   
    private ScoreScript scoreScript;
    private void OnTriggerEnter2D(Collider2D other)
   {
       if (other.CompareTag("Player"))
       {
           
            scoreScript.AddScore();
            

        Destroy(gameObject);
       }
   }






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
