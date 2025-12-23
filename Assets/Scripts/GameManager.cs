using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score = 0;
    public int targetScore = 5;

    public TextMeshProUGUI scoreText;
    public GameObject winScreen;

    private void Awake() => instance = this;

    public void AddScore(int value)
    {
        score += value;
        /*scoreText.text = score.ToString();

        if (score >= targetScore)
        {
            Win();
        }*/
        Debug.Log("Score: " + score);
    }

    void Win()
    {
        winScreen.SetActive(true);
        Time.timeScale = 0f;
    }
}
