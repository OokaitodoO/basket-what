using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Manager/Audio",
    fileName = "AudioStorage")]
public class AudioObject : ScriptableObject
{
    public List<AudioData> audioList;
    
    [Serializable]
    public class AudioData
    {
        public string name;
        public AudioClip audio;
    }

}
