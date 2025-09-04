using UnityEngine;

[System.Serializable]
public class FrequencyBandData
{
    [Header("Band Values")]
    public float rawValue;
    public float smoothedValue;
    public float normalizedValue;
    public float bufferValue;

    [Header("Band Properties")]
    public float frequencyRange;
    public float centerFrequency;

    [Header("Smoothing")]
    public float smoothingFactor = 0.8f;
    public float bufferDecreaseRate = 0.005f;
    public float bufferIncreaseRate = 0.1f;

    private float maxValue = 0.001f; // Avoid division by zero
    private float bufferDecrease = 0.005f;
    private float historySum = 0f;
    private int historyCount = 0;
    private const int maxHistoryCount = 10;

    public void UpdateBand(float newValue)
    {
        rawValue = newValue * 10f;

        // Update maximum value for normalization
        if (rawValue > maxValue)
        {
            maxValue = rawValue;
        }

        // 1. Smooth -> 2. Buffer -> 3. Normalize -> 4. Update History
        // This way we ensure that the buffer and history are based on the smoothed value
        smoothedValue = Mathf.Lerp(smoothedValue, rawValue, smoothingFactor);
        UpdateBuffer();
        normalizedValue = Mathf.Clamp01(rawValue / maxValue);
        UpdateHistory();
    }

    private void UpdateBuffer()
    {
        if (rawValue > bufferValue)
        {
            bufferValue = rawValue;
            bufferDecrease = bufferDecreaseRate;
        }
        else
        {
            bufferValue -= bufferDecrease;
            bufferDecrease *= 1.2f; // Accelerate decrease
            bufferDecrease = Mathf.Clamp(bufferDecrease, 0.001f, 0.1f);
        }

        // Ensure buffer doesn't go below zero
        bufferValue = Mathf.Max(0f, bufferValue);
    }

    private void UpdateHistory()
    {
        historySum += rawValue;
        historyCount++;

        if (historyCount > maxHistoryCount)
        {
            historySum -= (historySum / historyCount);
            historyCount = maxHistoryCount;
        }
    }

    public float GetAverageValue()
    {
        return historyCount > 0 ? historySum / historyCount : 0f;
    }

    public float GetPeakValue()
    {
        return maxValue;
    }

    public bool IsAboveThreshold(float threshold)
    {
        return normalizedValue > threshold;
    }

    public void Reset()
    {
        rawValue = 0f;
        smoothedValue = 0f;
        normalizedValue = 0f;
        bufferValue = 0f;
        maxValue = 0.001f;
        bufferDecrease = bufferDecreaseRate;
        historySum = 0f;
        historyCount = 0;
    }

    public void SetFrequencyRange(float minFreq, float maxFreq)
    {
        frequencyRange = maxFreq - minFreq;
        centerFrequency = (minFreq + maxFreq) / 2f;
    }
}

