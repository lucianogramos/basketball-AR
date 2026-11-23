using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int score = 0;

    [SerializeField]
    private TMP_Text scoreText;

    public void IncrementScore()
    {
        score++;
        scoreText.text = "Acertos: " + score.ToString();
    }
}
