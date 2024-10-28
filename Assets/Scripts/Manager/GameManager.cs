using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //Singleton 
    public static GameManager Instance;

    public float time;
    public int score;
    public int highScore;

    private GameState _currentState;
    public GameState currentState
    {
        get
        {
            return _currentState;
        }
    }
    private TextMeshProUGUI _countDownText;

    public delegate void OnGameStart();
    public static OnGameStart onGameStart;
    
    
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            if (PlayerPrefs.HasKey("HighScore"))
            {
                Debug.Log($"Has key");
                highScore = PlayerPrefs.GetInt("HighScore");
            }
            else
            {
                Debug.Log($"No key");
                PlayerPrefs.SetInt("HighScore", 0);
            }
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        Debug.Log($"Get from playerPref (High score value) : {PlayerPrefs.GetInt("HighScore")}");

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F9))
        {
            Debug.Log($"Playerpref saved");
            PlayerPrefs.Save();
        }
        if (Input.GetKeyDown(KeyCode.F10))
        {
            Debug.Log($"Delete key");
            PlayerPrefs.DeleteKey("HighScore");
        }

        if (Input.GetKeyDown(KeyCode.F11))
        {
            Debug.Log($"Set key value");
            PlayerPrefs.SetInt("HighScore", 10);
        }
#endif
    }

    private void Start()
    {
        _currentState = GameState.Default;
    }

    private void OnEnable()
    {
        Timer.onTimeUp += OnTimeUp;
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded; 
    }
    private void OnDisable()
    {
        Timer.onTimeUp -= OnTimeUp;
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded; 
    }
    
    private void OnTimeUp()
    {
        _currentState = GameState.GameOver;
        highScore = CheckHighScore();
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameOver");
    }

    private int CheckHighScore()
    {
        if (score > highScore)
        {
            PlayerPrefs.Save();
            return score;
        }
        else
        {
            return highScore;
        }
    }

    private void SceneManagerOnsceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name is "Gameplay")
        {
            Debug.Log($"Here gamePlay scene");
            if (!_countDownText)
            {
                _countDownText = GameObject.FindWithTag("CountDownTime").GetComponent<TextMeshProUGUI>();
                _countDownText.SetText(" ");
            }
            //Count down to start.
            StartCoroutine(GettingReady());
            //trigger timer.
            //Stop timer and collect score to show in gameOver scene.
        }
    }

    IEnumerator GettingReady()
    {
        //wait for transition scene
        yield return new WaitForSeconds(2.5f);
        _currentState = GameState.GettingReady;
        //Count down to 3 to 1
        _countDownText.SetText("3");
        yield return new WaitForSeconds(1f);
        _countDownText.SetText("2");
        yield return new WaitForSeconds(1f);
        _countDownText.SetText("1");
        yield return new WaitForSeconds(1f);
        _countDownText.SetText("Start!!");
        yield return new WaitForSeconds(1f);
        var textPanel = _countDownText.transform.parent.gameObject;
        var textCanvas = textPanel.transform.parent.gameObject;
        textCanvas.SetActive(false);
        //Game start here
        onGameStart?.Invoke();
        _currentState = GameState.Play;
    }
}
