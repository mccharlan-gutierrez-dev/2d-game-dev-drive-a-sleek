using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstacle;
    void Start()
    {
        int spawnTime = 6;
        Invoke("spawnObstacle", spawnTime);
        
    }
    void spawnObstacle()
    {
        Instantiate(obstacle, transform.position, Quaternion.identity);
        int spawnTime = 6;
        Invoke("spawnObstacle", spawnTime);
    }
}
