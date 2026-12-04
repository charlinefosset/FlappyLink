using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
   public GameObject pillarPrefab;

   private float timer = 0f;

   
    void Start()
    {
        
    }

    
    void Update()
    {
         timer += Time.deltaTime;

        if (timer >= 2f)
        {
            Debug.Log("2 secondes écoulées");
            SpawnPillar();
            timer = 0f;
        }
    }
    //new Vector3(position.x, position.y, 0.0f);

    private void SpawnPillar()
    {
        // var position = new Vector3(Random.Range(-10.0f, 10.0f), 0, Random.Range(-10.0f, 10.0f))
        var position = new Vector3( transform.position.x, Random.Range(0.0f, 3.0f), 0.0f);
        Instantiate(pillarPrefab,position, transform.rotation);
    }
}
