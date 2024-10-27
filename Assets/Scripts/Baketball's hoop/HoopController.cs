using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HoopController : MonoBehaviour
{
    private HoopStateContext _hoopStateContext;

    public HoopStateContext HoopStateContext
    {
        get
        {
            return _hoopStateContext;
        }
    }

    private IHoopState _staticState, _linearState, _giantState, _rotateState;

    public Vector3 originPos { get; private set; }
    public Vector3 originScale { get; private set; }
    public Quaternion originRotation { get; private set; }

    [Header("Linear move state attributes")]
    public float speed;
    public float moveDistance;
    public bool isReverse;

    [Header("Giant hoop state attributes")]
    public float giantScale;

    [Header("Rotate hoop state attributes")]
    public float angle;
    
    private void Start()
    {
        _hoopStateContext = new HoopStateContext(this);

        _staticState = gameObject.AddComponent<StaticHoopState>();
        _linearState = gameObject.AddComponent<LinearMoveHoopState>();
        _giantState = gameObject.AddComponent<GiantState>();
        _rotateState = gameObject.AddComponent<HoopRotateState>();
        
        originPos = transform.position;
        originScale = transform.localScale;
        originRotation = transform.rotation;
    }

    public void StaticState()
    {
        _hoopStateContext.Transition(_staticState);
    }

    public void LinearMoveState()
    {
        _hoopStateContext.Transition(_linearState);
    }

    public void GiantHoopState()
    {
        _hoopStateContext.Transition(_giantState);
    }

    public void RotateHoopState()
    {
        _hoopStateContext.Transition(_rotateState);
    }
}
