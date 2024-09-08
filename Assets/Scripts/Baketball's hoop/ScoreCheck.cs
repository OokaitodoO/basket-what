using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCheck : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Ball":
                GameManager.Instance.score += 1;
                break;
            case "FireBall":
                GameManager.Instance.score += 5;
                break;
            case "IceBall":
                GameManager.Instance.score += 3;
                break;
            case "RockBall":
                GameManager.Instance.score += 2;
                break;
            default:
                break;
        }
    }
}
