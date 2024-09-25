using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudienceAnimation : MonoBehaviour
{
    private string[] animationName =
    {
        "applause", "applause2", "celebration", "celebration2", "celebration3"
    };
    
    private Animation _animation;
    // Start is called before the first frame update
    void Start()
    {
        if (!_animation)
            _animation = GetComponent<Animation>();
        _animation.Play(RandomAnimationName());
    }

    private string RandomAnimationName()
    {
        int randNum = Random.Range((int)0, (int)5);
        return animationName[randNum];
    }
}
