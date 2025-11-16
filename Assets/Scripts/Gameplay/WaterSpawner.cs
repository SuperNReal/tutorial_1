using UnityEngine;

public class WaterSpawner : MonoBehaviour
{
    public GameObject WaterDrop;
    public Transform pointA;
    public Transform pointB;
    public float spawnTime = 2f;
    private float timer;
    private int score = 0;


    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= spawnTime)
        {
            score++;
            Debug.Log(score);
            SpawnObject();
            timer = 0f;
        }
    }

    void SpawnObject()
    {
        float randomX = Random.Range(pointA.transform.position.x, pointB.transform.position.x);
        float randomY = Random.Range(pointA.transform.position.y, pointB.transform.position.y);
        Vector2 randomPos = new Vector2(randomX, randomY);

        Instantiate(WaterDrop, randomPos, Quaternion.identity);
    }
}
