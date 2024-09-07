using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //Singleton
    public static AudioManager Instance;
    
    //Data
    public AudioObject audioDataBase;
    public Dictionary<string, AudioSource> audioData;
    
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


    // Start is called before the first frame update
    void Start()
    {
        //Add all audio from ScriptableObject to Dictionary data structure
        //for getting ready to use.
        if (audioDataBase.audioData.Count > 0)
        {
            foreach (var data in audioDataBase.audioData)
            {
                audioData.TryAdd(data.name, data.audio);
            }    
        }
    }
}
