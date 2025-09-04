using UnityEngine;

[System.Serializable]
public class BeatData
{
    [Header("Beat Information")]
    public float timestamp;
    public float confidence;
    public BeatType type;
    public BeatIntensity intensity;

    [Header("Audio Analysis")]
    public float energy;
    public float spectralFlux;
    public int dominantBand;
    public float bandValue;
    public float overallVolume;

    [Header("Timing")]
    public float bpm;
    public float timeToNextBeat;
    public int beatNumber;

    public BeatData()
    {
        timestamp = Time.time;
        confidence = 0f;
        type = BeatType.Unknown;
        intensity = BeatIntensity.Medium;
        energy = 0f;
        spectralFlux = 0f;
        dominantBand = 0;
        bandValue = 0f;
        overallVolume = 0f;
        bpm = 0f;
        timeToNextBeat = 0f;
        beatNumber = 0;
    }

    public BeatData(float timestamp, float confidence, BeatType type = BeatType.Unknown)
    {
        this.timestamp = timestamp;
        this.confidence = confidence;
        this.type = type;
        this.intensity = DetermineIntensity(confidence);
        energy = 0f;
        spectralFlux = 0f;
        dominantBand = 0;
        bandValue = 0f;
        overallVolume = 0f;
        bpm = 0f;
        timeToNextBeat = 0f;
        beatNumber = 0;
    }

    private BeatIntensity DetermineIntensity(float confidence)
    {
        if (confidence > 0.8f) return BeatIntensity.High;
        if (confidence > 0.5f) return BeatIntensity.Medium;
        return BeatIntensity.Low;
    }

    public bool IsValid()
    {
        return confidence > 0.1f && timestamp > 0f;
    }

    public override string ToString()
    {
        return $"Beat: {type} | Confidence: {confidence:F2} | Intensity: {intensity} | Band: {dominantBand} | Time: {timestamp:F2}";
    }
}
