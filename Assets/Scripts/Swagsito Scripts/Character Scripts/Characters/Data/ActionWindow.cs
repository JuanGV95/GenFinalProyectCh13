using System;
using UnityEngine;

[Serializable]
public class ActionWindow
{
    public bool enabled = true;

    [Range(0f, 1f)] public float start;

    [Range(0f, 1f)] public float end = 1f;

    public bool IsOpen(float normalizedTime)
    {
        return enabled && normalizedTime >= start && normalizedTime <= end;
    }
}