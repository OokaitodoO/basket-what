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
    private float _timer;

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
        _timer = timeLimit;
    }

    // Update is called once per frame
    void Update()
    {
        if(!_isTimer) return;
        
        timeText.SetText($"Time left : {(int)_timer} sec");
        _timer -= Time.deltaTime;
        if (_timer <= 0)
        {
            //Time's up!
            _isTimer = false;
            onTimeUp?.Invoke();
        }
    }
}
