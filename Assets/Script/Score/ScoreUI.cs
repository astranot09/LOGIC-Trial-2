using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text scoreText;

    public void Start()
    {
        scoreText = GameObject.Find("ScoreCount").GetComponent<TMP_Text>();
        if (scoreText == null)
            Debug.LogError("scoreText not found in child objects");
        scoreText.text = ScoreManager.instance.scoreCount.ToString();
    }

    public void UpdateScore()
    {
        scoreText.text = ScoreManager.instance.scoreCount.ToString();
    }
}
