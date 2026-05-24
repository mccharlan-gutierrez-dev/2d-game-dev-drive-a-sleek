using TMPro;
using UnityEngine;

public class gameOverCanvas : MonoBehaviour
{
    public TextMeshProUGUI txtScore, txtHighScore;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        txtScore.text = GameManger.score.ToString();
        txtHighScore.text = GameManger.highScore.ToString();
    }
}
