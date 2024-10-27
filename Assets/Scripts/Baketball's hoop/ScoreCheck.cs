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
    
    private void Start()
    {
        _effectManager = EffectManager.Instance;

        _cmPerlin = vCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Ball":
                GameManager.Instance.score += 1;
                Instantiate(_effectManager.EffectDict["Normal"], transform.position, Quaternion.identity);
                StartCoroutine(ShakeCamera(duration));
                break;
            case "FireBall":
                GameManager.Instance.score += 5;
                Instantiate(_effectManager.EffectDict["Fire"], transform.position, Quaternion.identity);
                StartCoroutine(ShakeCamera(duration));
                break;
            case "IceBall":
                GameManager.Instance.score += 3;
                Instantiate(_effectManager.EffectDict["Ice"], transform.position, Quaternion.identity);
                StartCoroutine(ShakeCamera(duration));
                break;
            case "RockBall":
                GameManager.Instance.score += 2;
                Instantiate(_effectManager.EffectDict["Rock"], transform.position, Quaternion.identity);
                StartCoroutine(ShakeCamera(duration));
                break;
            default:
                break;
        }
    }

    private IEnumerator ShakeCamera(float duration)
    {
        _cmPerlin.m_AmplitudeGain = amplitude;
        yield return new WaitForSeconds(duration);
        _cmPerlin.m_AmplitudeGain = 0;
    }
    
}
