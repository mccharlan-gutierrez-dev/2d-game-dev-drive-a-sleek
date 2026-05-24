using UnityEngine;

public class eggSpawner : MonoBehaviour
{
    public GameObject egg;
    void Start()
    {
        float spawnTime = Random.Range(1f, 6f);
        Invoke("spawnEgg", spawnTime);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void spawnEgg()
    {

        float randomY;
        if (GameManger.score <= 10) randomY = Random.Range(-3.63f, -2.88f);
        else if (GameManger.score <= 20) randomY = Random.Range(-3.63f, -2f);
        else randomY = Random.Range(-3.63f, -1.08f);

            Vector3 spawnPos = new Vector3(transform.position.x, randomY, 0f); 

        Instantiate(egg, spawnPos, Quaternion.identity);

        float spawnTime;
        if (GameManger.score >= 15) spawnTime = 2f;
        else if (GameManger.score >= 10) spawnTime = 3f;
        else if (GameManger.score >= 5) spawnTime = 4f;
        else spawnTime = 5f;

        Invoke("spawnEgg", spawnTime);
    }
}
