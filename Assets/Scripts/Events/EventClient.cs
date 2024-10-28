using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class EventClient : MonoBehaviour
{
    [Header("Time reference")] 
    public Timer timer;
    
    [Header("Wind event")]
    [Tooltip("Time to call wind event")]
    [Range(1, 190)]
    public int windTime;
    [Tooltip("Wind event game object")]
    public GameObject windEventObj;
    
    [Header("Slow motion event")]
    [Tooltip("Time to call slow motion event")]
    [Range(1, 190)]
    public int slowTime;
    [Tooltip("Slow motion event game object")]
    public GameObject slowMotionEventObj;
    
    [Header("End all event")] 
    [Tooltip("Time to disable all event")] 
    [Range(1, 190)]
    public int endAllEventTime;

    [Header("WTF Bonus")] 
    [Tooltip("Time to call Bonus event")]
    [Range(1, 190)]
    public int bonusTime;
    [Tooltip("Ball spawner")] 
    public Spawner spawner;
    [Tooltip("Rate to spawn ball on bonus event time")]
    [Range(0.1f, 1)]
    public float spawnRate;

    [Header("Audio")] 
    public AudioObject audioData;
    private Dictionary<string, AudioClip> _audioDict = new Dictionary<string, AudioClip>();
    
    
    private List<GameObject> _eventObjects = new List<GameObject>();
    private Dictionary<string, bool> _eventCalled = new Dictionary<string, bool>();
    
    // Start is called before the first frame update
    void Start()
    {
        EventInit();
        DisableAllEvent();
        
        //Init sound data
        foreach (var data in audioData.audioList)
        {
            _audioDict.TryAdd(data.name, data.audio);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (EventCallCondition(windTime, _eventCalled["WindEvent"]))
        {
            //call event here
            windEventObj.SetActive(true);
            PlaySound(_audioDict["Windy"]);
            _eventCalled["WindEvent"] = true;
        }
        else if (EventCallCondition(slowTime, _eventCalled["SlowMotionEvent"]))
        {
            //disable event
            DisableEvent(windEventObj);
            
            slowMotionEventObj.SetActive(true);
            PlaySound(_audioDict["Drag"]);
            _eventCalled["SlowMotionEvent"] = true;
        }
        else if (EventCallCondition(endAllEventTime, _eventCalled["EndAllEvent"]))
        {
            DisableAllEvent();
            _eventCalled["EndAllEvent"] = true;
        }
        else if (EventCallCondition(bonusTime, _eventCalled["BonusEvent"]))
        {
            DisableAllEvent();
            spawner.spawnRate = spawnRate;
            _eventCalled["BonusEvent"] = true;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        var source = GetComponent<AudioSource>();
        source.clip = clip;
        source.Play();
    }

    /// <summary>
    /// Used to check if it's time for call event.
    /// </summary>
    /// <param name="time">Time to call event</param>
    /// <param name="called">The event is called?</param>
    /// <returns>Return true, when that event have never called. False, when event already called.</returns>
    private bool EventCallCondition(float time, bool called)
    {
        return timer.TimeCounter <= time && !called ? true : false;
    }
    
    /// <summary>
    /// Initialization the game events
    /// </summary>
    private void EventInit()
    {
        //Wind event
        _eventObjects.Add(windEventObj);
        _eventCalled.TryAdd("WindEvent", false);
        windEventObj.SetActive(false);
        
        //Slow motion event
        _eventObjects.Add(slowMotionEventObj);
        _eventCalled.TryAdd("SlowMotionEvent", false);
        slowMotionEventObj.SetActive(false);
        
        //End all event 
        _eventCalled.TryAdd("EndAllEvent", false);
        
        //Bonus time event
        _eventCalled.TryAdd("BonusEvent", false);
    }

    /// <summary>
    /// Ise to disable all event game object.
    /// </summary>
    private void DisableAllEvent()
    {
        foreach (GameObject obj in _eventObjects)
        {
            obj.SetActive(false);
        }
    }
    
    /// <summary>
    /// Used to disable event game object.
    /// </summary>
    /// <param name="eventObj">Event game object</param>
    private void DisableEvent(GameObject eventObj)
    {
        eventObj.SetActive(false);
    }
}
