using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveData
{
    public static void SaveIntData(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
    }

    public static int ReadIntData(string key)
    {
        return PlayerPrefs.GetInt(key);
    }
    
    //Delete all key
    public static void DeleteSave()
    {
        PlayerPrefs.DeleteAll();
    }
    
    //Delete at key
    public static void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }
}
