using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManger : MonoBehaviour
{
    public static GameManger Instance;

    public TextMeshProUGUI scoreText;

    public static int score = 0;
    public static int highScore = 0;

    public GameObject SFXinstance;
    void Start()
    {
        highScore = PlayerPrefs.GetInt("highScore", 0);
        score = 0;
        if (Instance == null)
        {
            Instance = this;
        
        }
    }
    public void playSFX(AudioClip clip, int volume, Transform t)
    {
        AudioSource aud = Instantiate(SFXinstance, t.position, Quaternion.identity).GetComponent<AudioSource>();
        aud.clip = clip;
        aud.volume = volume;
        aud.Play();
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = score.ToString();
    }
    public static void checkHighScore()
    {
        if(highScore < score)
        {
            PlayerPrefs.SetInt("highScore", score);
            highScore = score;
        }
    }
}
