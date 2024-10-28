using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance;
    
    public EffectScriptObject effectDataBase;

    public Dictionary<string, GameObject> EffectDict = new Dictionary<string, GameObject>();

    private void OnEnable()
    {
        if (!Instance)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if (effectDataBase)
        {
            foreach (var effect in effectDataBase.Effects)
            {
                EffectDict.TryAdd(effect.name, effect.effect);
            }
        }

        Debug.Log($"Dict count : {EffectDict.Count}");
        // for (int a = 0; a < a; a++)
        // {
        //     
        // }
    }
}
