using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject gameOverText;
    public TextMeshProUGUI finalScoreText; // <- Add this
    public TextMeshProUGUI scoreText;

    private bool isGameOver = false;
    private int score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (isGameOver && (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddScore(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        score += amount;
        scoreText.text = "Score: " + score.ToString();
    }

    public void GameOver()
    {
        gameOverText.SetActive(true);
        finalScoreText.text = "Final Score: " + score.ToString(); // <- Set the final score text
        finalScoreText.gameObject.SetActive(true); // <- Make sure it's visible
        isGameOver = true;
    }
}
