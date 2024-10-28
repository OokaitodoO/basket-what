using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbsPopUpEvent : MonoBehaviour
{
    /// <summary>
    /// Use to show text pop up event when event called.
    /// </summary>
    /// <param name="popUpPrefab"></param>
    public void EventPopUp(GameObject popUpPrefab)
    {
        GameObject panel = GameObject.FindWithTag("HUDCanvasPanel");
        GameObject prefab = Instantiate(popUpPrefab, panel.transform);
    }
    
    
}
