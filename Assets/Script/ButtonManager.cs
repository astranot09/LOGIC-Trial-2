using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ButtonManager : MonoBehaviour
{
    public static ButtonManager instance;
    public GameObject bestScorePanel;
    public TMP_Text bestScoreText;

    public LeaderboardManager leaderboardManager;


    void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        leaderboardManager = GameObject.Find("LeaderBoardManager")?.GetComponent<LeaderboardManager>();
    }

    public void Play()
    {
        SceneController.instance.LoadScene("SampleScene");
    }
    public void ReloadCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneController.instance.LoadScene(currentScene.name);
    }
    public void MainMenu()
    {
        SceneController.instance.LoadScene("MainMenu");
        PauseController.SetPause(false);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void bestScore()
    {
        bestScorePanel.SetActive(!bestScorePanel.activeSelf);

        float score = leaderboardManager.GetBestScore();
        if (score <= 0)
            bestScoreText.text = "0";
        else
            bestScoreText.text = score.ToString();
    }
}
