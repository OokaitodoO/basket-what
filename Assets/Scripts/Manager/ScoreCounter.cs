using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    [Header("HighScore")] 
    public bool hasHighScore;
    public TextMeshProUGUI highScoreText;

    private void Start()
    {
        if(!hasHighScore)
            if(!highScoreText)
                return;
    }

    // Update is called once per frame
    void Update()
    {
        if(scoreText)
            scoreText.SetText($"Score : {GameManager.Instance.score}");
        
        if(!hasHighScore) return;
        highScoreText.SetText($"HighScore : {GameManager.Instance.highScore}");
    }
}
