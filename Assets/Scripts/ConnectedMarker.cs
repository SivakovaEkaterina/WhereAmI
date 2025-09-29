using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ConnectedMarker 
{
    public GameObject startMarker;
    public GameObject endMarker;
    public float distance;
    public float travelTime;
    public LineType lineType;
    public LineRenderer lineRenderer;

    [SerializeField, HideInInspector]
    private LineType _previousLineType;

    public ConnectedMarker()
    {
        startMarker = null;
        endMarker = null;
        distance = 0;
        travelTime = 0;
        lineType = LineType.RedCorridor;
        lineRenderer = null;
        _previousLineType = lineType;
    }

    public bool HasLineTypeChanged()
    {
        bool hasChanged = _previousLineType != lineType;
        _previousLineType = lineType;
        return hasChanged;
    }
}
