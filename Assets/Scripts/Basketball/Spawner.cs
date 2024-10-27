using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    public int limitBallQueue = 5;
    
    //WARNING set in scene, careful when the scene has problem
    //this config will be missing
    public GameObject[] ballPrefabs;
    
    public Queue<GameObject> ballQueue = new Queue<GameObject>();

    public delegate void OnSpawn();
    public static OnSpawn onSpawn;

    private void OnEnable()
    {
        onSpawn += Spawn;
        GameManager.onGameStart += StartSpawn;
    }

    private void OnDisable()
    {
        onSpawn -= Spawn;
        GameManager.onGameStart -= StartSpawn;
    }

    private void Start()
    {
        for (int i = 0; i < limitBallQueue; i++)
        {
            ballQueue.Enqueue(AddRandomBall());
        }
    }

    /*private void Update()
    {
        Debug.Log($"Queue : {ballQueue.Count}");
    }*/

    private void StartSpawn()
    {
        var go = Instantiate(ballQueue.Dequeue());
    }
    
    private void Spawn()
    {
        StartCoroutine(DelaySpawn());
    }

    IEnumerator DelaySpawn()
    {
        yield return new WaitForSeconds(1);
        var go = Instantiate(ballQueue.Dequeue());
        ballQueue.Enqueue(AddRandomBall());
    }

    private GameObject AddRandomBall()
    {
        int num = Random.Range((int)0, (int)4);
        Debug.Log($"Random number : {num}");
        return ballPrefabs[num];
    }
}
