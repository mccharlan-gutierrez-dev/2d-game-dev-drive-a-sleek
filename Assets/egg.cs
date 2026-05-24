using UnityEngine;

public class egg : MonoBehaviour
{
   
    public GameObject collectedParticles;
    public AudioClip collectSFX;
    
    private void Start()
    {
       
    }
    private void Update()
    {
        
    }
    private void FixedUpdate()
    {
       
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameObject p = Instantiate(collectedParticles, transform.position, Quaternion.identity);
            Destroy(p, .11f);
            GameManger.score += 1;
            GameManger.Instance.playSFX(collectSFX, 1, transform);
            Destroy(gameObject);
        }
    }
}
