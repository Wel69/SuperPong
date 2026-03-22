using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int leftScore = 0;
    public int rightScore = 0;

    public TextMeshProUGUI scoreLeftText;
    public TextMeshProUGUI scoreRightText;

    public Ball ballPrefab;
    private Ball currentBall;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        SpawnBall();
        UpdateScoreUI();
    }

    public void ScorePoint(bool ballEnteredLeftGoal)
    {
        if (ballEnteredLeftGoal)
            rightScore++;
        else
            leftScore++;

        UpdateScoreUI();

        if (currentBall != null)
            Destroy(currentBall.gameObject);

        SpawnBall();
    }

    private void SpawnBall()
    {
        if (ballPrefab == null)
        {
            Debug.LogError("Ball prefab não está atribuído no GameManager.");
            return;
        }

        currentBall = Instantiate(ballPrefab, Vector3.zero, Quaternion.identity);
        currentBall.gameObject.tag = "Ball";
    }

    void UpdateScoreUI()
    {
        scoreLeftText.text = leftScore.ToString();
        scoreRightText.text = rightScore.ToString();
    }
}