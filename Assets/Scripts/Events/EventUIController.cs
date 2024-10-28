using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class EventUIController : MonoBehaviour
{
    public TextMeshProUGUI title;
    public string eventName;
    public TextMeshProUGUI subText1;
    public string subText1Passage;
    public TextMeshProUGUI subText2;
    public string subText2Passage;

    private void Start()
    {
        if(!string.IsNullOrWhiteSpace(eventName))
            title.SetText(eventName);
        
        if (!subText1)
        {
            Destroy(subText1);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(subText1Passage))
            {
                subText1.SetText(subText1Passage);
            }
        }
        
        if (!subText2)
        {
            Destroy(subText2);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(subText2Passage))
            {
                subText2.SetText(subText2Passage);
            }
        }
    }

    public void SetSubText(string passage1)
    {
        subText1.SetText(passage1);
    }
    
    public void SetSubText(string passage1, string passage2)
    {
        subText1.SetText(passage1);
        subText2.SetText(passage2);
    }
}
