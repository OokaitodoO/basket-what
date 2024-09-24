using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Manager/Effect",
    fileName = "EffectDataBase")]
public class EffectScriptObject : ScriptableObject
{
    public Data[] Effects ;
    
    [Serializable]
    public class Data
    {
        public string name;
        public GameObject effect;
    }
}
