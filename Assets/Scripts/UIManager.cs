using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;

    public Button muteButton;
    public GameObject muteOverlayIcon; // <-- This is your mute symbol image

    public TextMeshProUGUI winText;
    public TextMeshProUGUI loseText;
    public Button restartButton;

    private void Start()
    {
        UpdateLives(GameManager.Instance.lifes);
        UpdateScore(GameManager.Instance.score);

        if (muteButton != null)
            muteButton.onClick.AddListener(ToggleMute);

        UpdateMuteOverlay();

        if (winText != null)
            winText.gameObject.SetActive(false);

        if (loseText != null)
            loseText.gameObject.SetActive(false);

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
            restartButton.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        UpdateLives(GameManager.Instance.lifes);
        UpdateScore(GameManager.Instance.score);
    }

    public void UpdateLives(int lives)
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private void ToggleMute()
    {
        GameManager.Instance.isMuted = !GameManager.Instance.isMuted;
        UpdateMuteOverlay();
    }

    private void UpdateMuteOverlay()
    {
        if (muteOverlayIcon != null)
            muteOverlayIcon.SetActive(GameManager.Instance.isMuted);
    }

    public void ShowWinMessage(int finalScore)
    {
        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = $"Board Cleared!\nFinal Score: {finalScore}";
        }

        if (loseText != null)
            loseText.gameObject.SetActive(false);

        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
    }

    public void ShowLoseMessage(int finalScore)
    {
        if (loseText != null)
        {
            loseText.gameObject.SetActive(true);
            loseText.text = $"Game Over!\nFinal Score: {finalScore}";
        }

        if (winText != null)
            winText.gameObject.SetActive(false);

        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
    }

    public void HideEndMessages()
    {
        if (winText != null)
            winText.gameObject.SetActive(false);
        if (loseText != null)
            loseText.gameObject.SetActive(false);
    }

    private void OnRestartClicked()
    {
        if (restartButton != null)
            restartButton.gameObject.SetActive(false);

        GameManager.Instance.RestartGame();
    }
}
