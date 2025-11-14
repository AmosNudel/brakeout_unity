using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int lifes = 3;
    public int score = 0;
    public bool isGameOver = false;
    public bool isMuted = false;

    // Combo
    private float comboTimeWindow = 0.5f;
    private float lastBrickDestroyedTime = 0f;
    private int comboMultiplier = 1;

    // Timer
    private float levelStartTime;

    // Brick tracking
    private HashSet<Brick> activeBricks = new HashSet<Brick>();

    public GameObject Ball;

    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Optional
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        levelStartTime = Time.time;
    }

    public void RegisterBrick(Brick brick)
    {
        activeBricks.Add(brick);
    }

    public void UnregisterBrick(Brick brick)
    {
        activeBricks.Remove(brick);

        if (!isGameOver && activeBricks.Count == 0)
        {
            OnAllBricksCleared();
        }
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        lifes--;

        if (lifes <= 0)
        {
            isGameOver = true;
            Debug.Log("Game Over!");
            Debug.Log("Final Score: " + score);

            // Show lose message on UI (add this method to UIManager later)
            UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
            if (uiManager != null)
            {
                uiManager.ShowLoseMessage(score);
            }
        }
    }

    public void AddScoreWithCombo(int basePoints)
    {
        float currentTime = Time.time;

        if (currentTime - lastBrickDestroyedTime <= comboTimeWindow)
        {
            comboMultiplier++;
        }
        else
        {
            comboMultiplier = 1;
        }

        lastBrickDestroyedTime = currentTime;

        int totalPoints = basePoints * comboMultiplier;
        score += totalPoints;

    }

    public void OnAllBricksCleared()
    {
        float elapsedTime = Time.time - levelStartTime;
        float bonusMultiplier = Mathf.Clamp(1f + (100f / elapsedTime), 1f, 3f);
        int finalScore = Mathf.RoundToInt(score * bonusMultiplier);

        isGameOver = true;

        // Destroy all balls
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        foreach (GameObject ball in balls)
        {
            Destroy(ball);
        }


        // Show win message on UI
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager != null)
        {
            uiManager.ShowWinMessage(finalScore);
        }
    }

    public void RestartGame()
    {
        lifes = 3;
        score = 0;
        isGameOver = false;
        comboMultiplier = 1;
        lastBrickDestroyedTime = 0f;
        levelStartTime = Time.time;

        // Destroy all remaining balls
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");
        foreach (GameObject ball in balls)
        {
            Destroy(ball);
        }

        // Clear old bricks (optional, if LevelBuilder places new ones)
        foreach (var brick in Object.FindObjectsByType<Brick>(FindObjectsSortMode.None))
        {
            Destroy(brick.gameObject);
        }

        // Rebuild level
        LevelBuilder builder = Object.FindFirstObjectByType<LevelBuilder>();
        if (builder != null)
        {
            builder.RebuildLevel(); // You�ll create this next
        }

        // Reset UI
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager != null)
        {
            uiManager.HideEndMessages();
            uiManager.UpdateLives(lifes);
            uiManager.UpdateScore(score);
        }

        SpawnInitialBall();

        Debug.Log("Game Restarted");
    }

    private void SpawnInitialBall()
    {
        GameObject paddle = GameObject.FindGameObjectWithTag("Paddle");
        if (paddle == null || Ball == null)
        {
            Debug.LogError("Paddle or BallPrefab missing!");
            return;
        }

        Vector2 spawnPosition = new Vector2(
            paddle.transform.position.x,
            paddle.transform.position.y + 0.33f // matches BallController offset
        );

        Instantiate(Ball, spawnPosition, Quaternion.identity);
    }


}
