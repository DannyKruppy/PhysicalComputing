
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CoconutGameManager gameManager;

    [Header("Menu Canvas")]
    [SerializeField] private CanvasGroup menuCanvasGroup;

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject scorecardPanel;

    [Header("Gameplay HUD")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text chainText;
    [SerializeField] private TMP_Text announcementText;

    [Header("Scorecard")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text ducksCaughtText;
    [SerializeField] private TMP_Text bombsCaughtText;
    [SerializeField] private TMP_Text ducksMissedText;
    [SerializeField] private TMP_Text maximumScoreText;
    [SerializeField] private TMP_Text leaderboardText;
    [SerializeField] private TMP_Text easterEggText;

    [Header("Leaderboard Settings")]
    [SerializeField] private int maximumLeaderboardEntries = 6;

    private const string LeaderboardKey = "CoconutLeaderboard";

    private readonly List<int> leaderboardScores =
        new List<int>();

    [Serializable]
    private class LeaderboardData
    {
        public List<int> scores = new List<int>();
    }

    private void Awake()
    {
        LoadLeaderboard();
        ShowMainMenu();
    }

    // ==================================================
    // MAIN MENU
    // ==================================================

    public void StartGame()
    {
        if (gameManager == null)
        {
            Debug.LogError(
                "GameManager has not been assigned to GameUIController."
            );

            return;
        }

        gameManager.StartRun();
    }

    public void ShowMainMenu()
    {
        SetMenuVisible(true);

        SetActivePanel(mainMenuPanel);

        HideWaveAnnouncement();
    }

    // ==================================================
    // GAMEPLAY
    // ==================================================

    public void ShowGameplay()
    {
        SetMenuVisible(false);

        HideWaveAnnouncement();
    }

    public void UpdateHUD(
        int wave,
        int totalWaves,
        int difficulty,
        int score,
        int chain,
        float multiplier)
    {
        if (waveText != null)
        {
            waveText.text =
                $"WAVE: {wave}/{totalWaves}";
        }

        if (difficultyText != null)
        {
            difficultyText.text =
                $"DIFFICULTY: {difficulty}";
        }

        if (scoreText != null)
        {
            scoreText.text =
                $"SCORE: {score}";
        }

        if (chainText != null)
        {
            chainText.text =
                $"CHAIN: {chain} ({multiplier:F2}x)";
        }
    }

    public void ShowWaveAnnouncement(string message)
    {
        if (announcementText == null)
            return;

        announcementText.text = message;
        announcementText.gameObject.SetActive(true);
    }

    public void HideWaveAnnouncement()
    {
        if (announcementText == null)
            return;

        announcementText.gameObject.SetActive(false);
    }

    // ==================================================
    // PAUSE MENU
    // ==================================================

    public void ShowPauseMenu()
    {
        SetMenuVisible(true);

        SetActivePanel(pauseMenuPanel);

        HideWaveAnnouncement();
    }

    public void ResumeGame()
    {
        if (gameManager != null)
            gameManager.ResumeGame();
    }

    public void RestartGame()
    {
        if (gameManager != null)
            gameManager.StartRun();
    }

    public void ReturnToMainMenu()
    {
        if (gameManager != null)
            gameManager.ReturnToMenu();
    }

    // ==================================================
    // SCORECARD
    // ==================================================

    public void ShowScorecard(
        int finalScore,
        int ducksCaught,
        int bombsCaught,
        int ducksMissed,
        int maximumPossibleScore,
        bool easterEgg)
    {
        AddLeaderboardScore(finalScore);

        SetMenuVisible(true);

        SetActivePanel(scorecardPanel);

        HideWaveAnnouncement();

        if (finalScoreText != null)
            finalScoreText.text = $"SCORE: {finalScore}";

        if (ducksCaughtText != null)
            ducksCaughtText.text = $"DUCKS CAUGHT: {ducksCaught}";

        if (bombsCaughtText != null)
            bombsCaughtText.text = $"BOMBS CAUGHT: {bombsCaught}";

        if (ducksMissedText != null)
            ducksMissedText.text = $"DUCKS MISSED: {ducksMissed}";

        if (maximumScoreText != null)
        {
            maximumScoreText.text =
                $"MAXIMUM POSSIBLE SCORE: {maximumPossibleScore}";
        }

        if (easterEggText != null)
        {
            easterEggText.gameObject.SetActive(easterEgg);

            if (easterEgg)
                easterEggText.text = "SECRET BONUS!";
        }

        UpdateLeaderboardDisplay();
    }

    // ==================================================
    // LEADERBOARD
    // ==================================================

    private void AddLeaderboardScore(int score)
    {
        leaderboardScores.Add(score);

        leaderboardScores.Sort(
            (a, b) => b.CompareTo(a)
        );

        int limit = Mathf.Max(1, maximumLeaderboardEntries);

        if (leaderboardScores.Count > limit)
        {
            leaderboardScores.RemoveRange(
                limit,
                leaderboardScores.Count - limit
            );
        }

        SaveLeaderboard();
    }

    private void LoadLeaderboard()
    {
        leaderboardScores.Clear();

        if (!PlayerPrefs.HasKey(LeaderboardKey))
            return;

        string json = PlayerPrefs.GetString(LeaderboardKey);

        if (string.IsNullOrEmpty(json))
            return;

        LeaderboardData data =
            JsonUtility.FromJson<LeaderboardData>(json);

        if (data != null && data.scores != null)
        {
            leaderboardScores.AddRange(data.scores);

            leaderboardScores.Sort(
                (a, b) => b.CompareTo(a)
            );
        }
    }

    private void SaveLeaderboard()
    {
        LeaderboardData data = new LeaderboardData();

        data.scores = new List<int>(leaderboardScores);

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(LeaderboardKey, json);
        PlayerPrefs.Save();
    }

    private void UpdateLeaderboardDisplay()
    {
        if (leaderboardText == null)
            return;

        if (leaderboardScores.Count == 0)
        {
            leaderboardText.text = "NO SCORES YET";
            return;
        }

        string display = "TOP SCORES\n";

        for (int i = 0; i < leaderboardScores.Count; i++)
        {
            display +=
                $"{i + 1}. {leaderboardScores[i]}\n";
        }

        leaderboardText.text = display;
    }

    // ==================================================
    // EXIT
    // ==================================================

    public void ExitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ==================================================
    // UI HELPERS
    // ==================================================

    private void SetActivePanel(GameObject panelToShow)
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(
                mainMenuPanel == panelToShow
            );

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(
                pauseMenuPanel == panelToShow
            );

        if (scorecardPanel != null)
            scorecardPanel.SetActive(
                scorecardPanel == panelToShow
            );
    }

    private void SetMenuVisible(bool visible)
    {
        if (menuCanvasGroup == null)
        {
            Debug.LogError(
                "Menu Canvas Group has not been assigned."
            );

            return;
        }

        menuCanvasGroup.alpha = visible ? 1f : 0f;
        menuCanvasGroup.interactable = visible;
        menuCanvasGroup.blocksRaycasts = visible;
    }
}
