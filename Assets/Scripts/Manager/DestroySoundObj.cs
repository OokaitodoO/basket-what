using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroySoundObj : MonoBehaviour
{
    private AudioSource _audioPlayer;
    // Start is called before the first frame update
    void Start()
    {
        _audioPlayer = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_audioPlayer.isPlaying)
        {
            Destroy(gameObject);
        }
    }
}
