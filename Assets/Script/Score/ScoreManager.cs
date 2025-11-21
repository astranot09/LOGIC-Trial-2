using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public float scoreCount;
    public float enemyDefeatedCount;
    public ScoreUI scoreUI;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        scoreCount = 0;
        scoreUI = GetComponent<ScoreUI>();
    }

    public void UpdateUI()
    {
        scoreUI.UpdateScore();
    }


}
