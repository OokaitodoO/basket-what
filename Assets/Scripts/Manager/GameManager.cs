using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //Singleton 
    public static GameManager Instance;

    public float time;
    public int score;

    private GameState _currentState;
    public GameState currentState
    {
        get
        {
            return _currentState;
        }
    }
    private TextMeshProUGUI _countDownText;
    
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    private void Start()
    {
        _currentState = GameState.Default;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded; 
    }
    
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded; 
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
        _currentState = GameState.Play;
    }
}
