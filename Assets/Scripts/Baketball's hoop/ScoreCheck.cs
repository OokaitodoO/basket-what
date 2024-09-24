using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCheck : MonoBehaviour
{
    private EffectManager _effectManager;
    private void Start()
    {
        _effectManager = EffectManager.Instance;
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Ball":
                GameManager.Instance.score += 1;
                Instantiate(_effectManager.EffectDict["Normal"], transform.position, Quaternion.identity);
                break;
            case "FireBall":
                GameManager.Instance.score += 5;
                Instantiate(_effectManager.EffectDict["Fire"], transform.position, Quaternion.identity);
                break;
            case "IceBall":
                GameManager.Instance.score += 3;
                Instantiate(_effectManager.EffectDict["Ice"], transform.position, Quaternion.identity);
                break;
            case "RockBall":
                GameManager.Instance.score += 2;
                Instantiate(_effectManager.EffectDict["Rock"], transform.position, Quaternion.identity);
                break;
            default:
                break;
        }
    }
    
}
