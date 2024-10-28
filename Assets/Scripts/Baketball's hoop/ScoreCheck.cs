using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class ScoreCheck : MonoBehaviour
{
    private EffectManager _effectManager;

    [Header("Camera")]
    [Tooltip("Virtual camera ref")]
    public CinemachineVirtualCamera vCam;
    [SerializeField]private CinemachineBasicMultiChannelPerlin _cmPerlin;

    [Tooltip("Shake amplitude")] 
    [Range(0, 5)]
    public float amplitude;
    [Tooltip("Duration of camera shaking")]
    [Range(0, 1)]
    public float duration;

    [Header("Sounds")] 
    public AudioObject audioData;
    public GameObject SFXPrefab;
    private Dictionary<string, AudioClip> _audioDict = new Dictionary<string, AudioClip>();
    
    private void Start()
    {
        _effectManager = EffectManager.Instance;

        _cmPerlin = vCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        
        //Init sounds
        foreach (var data in audioData.audioList)
        {
            _audioDict.TryAdd(data.name, data.audio);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Ball":
                GameManager.Instance.score += 1;
                Instantiate(_effectManager.EffectDict["Normal"], transform.position, Quaternion.identity);
                SpawnSound(_audioDict["Normal"]);
                StartCoroutine(ShakeCamera(duration));
                break;
            case "FireBall":
                GameManager.Instance.score += 5;
                Instantiate(_effectManager.EffectDict["Fire"], transform.position, Quaternion.identity);
                SpawnSound(_audioDict["Fire"]);
                StartCoroutine(ShakeCamera(duration));
                break;
            case "IceBall":
                GameManager.Instance.score += 3;
                Instantiate(_effectManager.EffectDict["Ice"], transform.position, Quaternion.identity);
                SpawnSound(_audioDict["Ice"]);
                StartCoroutine(ShakeCamera(duration));
                break;
            case "RockBall":
                GameManager.Instance.score += 2;
                Instantiate(_effectManager.EffectDict["Rock"], transform.position, Quaternion.identity);
                SpawnSound(_audioDict["Rock"]);
                StartCoroutine(ShakeCamera(duration));
                break;
            default:
                break;
        }
    }

    private void SpawnSound(AudioClip clip)
    {
        GameObject go = Instantiate(SFXPrefab, transform.position, Quaternion.identity);
        var audioSource = go.GetComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.Play();
    }

    private IEnumerator ShakeCamera(float duration)
    {
        _cmPerlin.m_AmplitudeGain = amplitude;
        yield return new WaitForSeconds(duration);
        _cmPerlin.m_AmplitudeGain = 0;
    }
    
}
