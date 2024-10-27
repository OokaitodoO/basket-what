using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HoopController : MonoBehaviour
{
    private HoopStateContext _hoopStateContext;

    private IHoopState _staticState, _linearState;

    [Header("Linear move state attribute")]
    public float speed;
    public float moveDistance;
    public bool isReverse;
    
    private void Start()
    {
        _hoopStateContext = new HoopStateContext(this);

        _staticState = gameObject.AddComponent<StaticHoopState>();
        _linearState = gameObject.AddComponent<LinearMoveHoopState>();
    }

    public void StaticState()
    {
        _hoopStateContext.Transition(_staticState);
    }

    public void LinearMoveState()
    {
        _hoopStateContext.Transition(_linearState);
    }
}
