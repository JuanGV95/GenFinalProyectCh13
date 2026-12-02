using System.Collections.Generic;
using UnityEngine;

public class InputBuffer
{
    private readonly Dictionary<BufferedInput, float> inputs = new();

    private readonly float bufferDuration;

    public InputBuffer(float bufferDuration = 0.2f)
    {
        this.bufferDuration = Mathf.Max(0f, bufferDuration);
    }

    public void Register(BufferedInput input)
    {
        inputs[input] = Time.time + bufferDuration;
    }

    public bool HasInput(BufferedInput input)
    {
        if (!inputs.TryGetValue(input, out float expirationTime))
            return false;

        if (Time.time <= expirationTime)
            return true;

        inputs.Remove(input);

        return false;
    }

    public bool TryConsume(BufferedInput input)
    {
        if (!HasInput(input))
            return false;

        inputs.Remove(input);

        return true;
    }

    public void Clear()
    {
        inputs.Clear();
    }
}