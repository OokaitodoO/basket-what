using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public delegate void OnTimeUp();
    public static OnTimeUp onTimeUp;

    public TextMeshProUGUI timeText;
    
    [Tooltip("Limit game time in second")]
    public float timeLimit;

    private bool _isTimer;
    public float TimeCounter { get; private set; }

    private void OnEnable()
    {
        GameManager.onGameStart += OnGameStart;
    }

    private void OnDestroy()
    {
        GameManager.onGameStart -= OnGameStart;
    }

    private void OnGameStart()
    {
        //do when game start
        _isTimer = true;
    }

    // Start is called before the first frame update
    void Start()
    {
        TimeCounter = timeLimit;
    }

    // Update is called once per frame
    void Update()
    {
        //Cheat in the editor
        #if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F1))
        {
            TimeCounter = 160;
        }
        if (Input.GetKeyDown(KeyCode.F2))
        {
            TimeCounter = 120;
        }
        if (Input.GetKeyDown(KeyCode.F3))
        {
            TimeCounter = 90;
        }
        if (Input.GetKeyDown(KeyCode.F4))
        {
            TimeCounter = 70;
        }
        if (Input.GetKeyDown(KeyCode.F5))
        {
            TimeCounter = 50;
        }
        if (Input.GetKeyDown(KeyCode.F6))
        {
            TimeCounter = 10;
        }
        #endif
        
        if(!_isTimer) return;
        
        timeText.SetText($"Time left : {(int)TimeCounter} sec");
        TimeCounter -= Time.deltaTime;
        if (TimeCounter <= 0)
        {
            //Time's up!
            _isTimer = false;
            onTimeUp?.Invoke();
        }

        
    }
}
