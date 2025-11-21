using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoseManager : MonoBehaviour
{

    public static LoseManager instance;
    private void Awake()
    {
        instance = this;
    }

    public GameObject losePanel;
    LeaderboardManager leaderboardManager;
    public TMP_Text scoreText;
    public TMP_Text enemiesDeadText;
    public TMP_Text bestScoreText;

    void Start()
    {
        leaderboardManager = GameObject.Find("LeaderBoardManager")?.GetComponent<LeaderboardManager>();
        losePanel.SetActive(false);
    }


    public void LoseSystem()
    {
        losePanel.SetActive(true);
        PauseController.SetPause(losePanel.activeSelf);
        scoreText.text = ScoreManager.instance.scoreCount.ToString();
        enemiesDeadText.text = ScoreManager.instance.enemyDefeatedCount.ToString();
        leaderboardManager.AddScore(ScoreManager.instance.scoreCount);
        bestScoreText.text = (leaderboardManager.GetBestScore()).ToString();
    }
    public void Restart()
    {
        losePanel.SetActive(false);
        PauseController.SetPause(losePanel.activeSelf);
        ButtonManager.instance.ReloadCurrentScene();
    }
    public void Exit()
    {
        losePanel.SetActive(false);
        PauseController.SetPause(losePanel.activeSelf);
        ButtonManager.instance.MainMenu();
    }
}
