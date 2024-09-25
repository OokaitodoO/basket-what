using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallQueueUI : MonoBehaviour
{
    public Image[] ballSprites;
    public Spawner spawner;

    private GameObject[] _balls;
    
    private void Awake()
    {
        foreach (var sprite in ballSprites)
        {
            sprite.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        GameManager.onGameStart += ActiveSprite;
    }

    private void OnDisable()
    {
        GameManager.onGameStart -= ActiveSprite;
    }

    private void Update()
    {
        if (spawner)
        {
            //Transform queue to array
            _balls = spawner.ballQueue.ToArray();
            
            for (int i=0; i<ballSprites.Length; i++)
            {
                ballSprites[i].sprite = _balls[i].GetComponent<ChargeBall>().mySprite;
            }
        }

        Debug.Log($"ballsprite : {ballSprites.Length}");
        Debug.Log($"ballqueue : {_balls.Length}");
    }

    private void ActiveSprite()
    {
        foreach (var sprite in ballSprites)
        {
            sprite.gameObject.SetActive(true);
        }
    }
}
