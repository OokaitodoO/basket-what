using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Manager/Audio",
    fileName = "AudioStorage")]
public class AudioObject : ScriptableObject
{
    public List<AudioData> audioData;
    
    [Serializable]
    public class AudioData
    {
        public string name;
        public AudioSource audio;
    }

}
