using UnityEngine;

public class ItemSpawn : MonoBehaviour
{
    public GameObject[] gameObjects;
    public float speed = 5f;
    public float timeSpawn = 1f;
    private float timer = 0f;
    public float minRangeX = -8f;
    public float maxRangeX = 8f;
    private float timeDestroy = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeSpawn && gameObjects.Length > 0 )
        {
            SpawnObstracle();
            timer = 0f;
        }
    }
    
    void SpawnObstracle()
    {
        int index = Random.Range(0, gameObjects.Length);
        Vector3 spawnPos = new Vector3(Random.Range(minRangeX, maxRangeX), transform.position.y, transform.position.z);

        Collider2D hit = Physics2D.OverlapCircle(spawnPos, 0.5f);
        if (hit != null)
        {
            return; // Skip spawning if there's a collision
        }
        GameObject clone = Instantiate(gameObjects[index], spawnPos, Quaternion.identity);
        clone.transform.position += Vector3.down * speed * Time.deltaTime;
        Destroy(clone, timeDestroy);
    }

    

}
