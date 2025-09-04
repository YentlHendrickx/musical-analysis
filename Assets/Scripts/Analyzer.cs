using UnityEngine;
using System.Collections.Generic;

public class AudioAnalyzer : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public int sampleSize = 1024;
    public FFTWindow fftWindow = FFTWindow.BlackmanHarris; // Different signals might work better with different windows

    [Header("Frequency Bands")]
    public int frequencyBandCount = 8;
    public FrequencyBandData[] frequencyBands;

    [Header("Beat Detection")]
    public BeatDetectionMethod detectionMethod = BeatDetectionMethod.EnergyBased; // Different detection methods might work better for different music styles
    public float beatSensitivity = 1.5f;
    public float beatCooldown = 0.1f;

    [Header("Energy Analysis")]
    public float energyThreshold = 0.3f;
    public int energyHistorySize = 43;

    [Header("Spectral Analysis")]
    public float spectralThreshold = 0.1f;
    public int spectralHistorySize = 20;

    // Private fields
    public float[] samples;
    private float[] previousSamples;
    private Queue<float> energyHistory;
    private Queue<float> spectralHistory;
    private float lastBeatTime;

    // Events
    public System.Action<BeatData> OnBeatDetected;
    public System.Action<float[]> OnSpectrumUpdated;

    private void Awake()
    {
        InitializeAnalyzer();
    }

    private void InitializeAnalyzer()
    {
        samples = new float[sampleSize];
        previousSamples = new float[sampleSize];
        energyHistory = new Queue<float>(energyHistorySize);
        spectralHistory = new Queue<float>(spectralHistorySize);

        frequencyBands = new FrequencyBandData[frequencyBandCount];
        for (int i = 0; i < frequencyBandCount; i++)
        {
            frequencyBands[i] = new FrequencyBandData();
        }
    }

    private void Update()
    {
        if (audioSource == null || !audioSource.isPlaying) return;

        AnalyzeAudio();
        DetectBeats();
    }

    private void AnalyzeAudio()
    {
        audioSource.GetSpectrumData(samples, 1, fftWindow);

        UpdateFrequencyBands();
        OnSpectrumUpdated?.Invoke(samples);

        System.Array.Copy(samples, previousSamples, sampleSize);
    }

    private void UpdateFrequencyBands()
    {
        int count = 0;
        for (int i = 0; i < frequencyBandCount; i++)
        {
            float average = 0;
            int sampleCount = (int)Mathf.Pow(2, i) * 2;

            if (i == frequencyBandCount - 1)
            {
                sampleCount += 2;
            }

            for (int j = 0; j < sampleCount && count < sampleSize; j++)
            {
                average += samples[count] * (count + 1);
                count++;
            }

            average /= sampleCount;
            frequencyBands[i].UpdateBand(average);

        }
    }

    private void DetectBeats()
    {
        if (Time.time - lastBeatTime < beatCooldown) return;

        bool beatDetected = false;
        BeatData beatData = new BeatData();

        switch (detectionMethod)
        {
            case BeatDetectionMethod.EnergyBased:
                beatDetected = DetectEnergyBasedBeat(ref beatData);
                break;
            case BeatDetectionMethod.SpectralFlux:
                beatDetected = DetectSpectralFluxBeat(ref beatData);
                break;
            case BeatDetectionMethod.FrequencyBand:
                beatDetected = DetectFrequencyBandBeat(ref beatData);
                break;
            case BeatDetectionMethod.Combined:
                beatDetected = DetectCombinedBeat(ref beatData);
                break;
        }

        if (beatDetected)
        {
            lastBeatTime = Time.time;
            OnBeatDetected?.Invoke(beatData);
        }
    }

    private bool DetectEnergyBasedBeat(ref BeatData beatData)
    {
        float currentEnergy = CalculateEnergy();

        // Add to history
        if (energyHistory.Count >= energyHistorySize)
        {
            energyHistory.Dequeue();
        }
        energyHistory.Enqueue(currentEnergy);

        if (energyHistory.Count < energyHistorySize) return false;

        // Calculate average energy
        float averageEnergy = 0f;
        foreach (float energy in energyHistory)
        {
            averageEnergy += energy;
        }
        averageEnergy /= energyHistory.Count;

        // Calculate variance
        float variance = 0f;
        foreach (float energy in energyHistory)
        {
            variance += Mathf.Pow(energy - averageEnergy, 2);
        }
        variance /= energyHistory.Count;

        // Beat detection based on energy spike
        float threshold = averageEnergy + (beatSensitivity * Mathf.Sqrt(variance));

        if (currentEnergy > threshold)
        {
            beatData.energy = currentEnergy;
            beatData.confidence = (currentEnergy - threshold) / threshold;
            beatData.timestamp = Time.time;
            return true;
        }

        return false;
    }

    private bool DetectSpectralFluxBeat(ref BeatData beatData)
    {
        float spectralFlux = CalculateSpectralFlux();

        // Add to history
        if (spectralHistory.Count >= spectralHistorySize)
        {
            spectralHistory.Dequeue();
        }
        spectralHistory.Enqueue(spectralFlux);

        if (spectralHistory.Count < spectralHistorySize) return false;

        // Calculate threshold
        float threshold = 0f;
        foreach (float flux in spectralHistory)
        {
            threshold += flux;
        }
        threshold = (threshold / spectralHistory.Count) * beatSensitivity;

        if (spectralFlux > threshold)
        {
            beatData.spectralFlux = spectralFlux;
            beatData.confidence = spectralFlux / threshold;
            beatData.timestamp = Time.time;
            return true;
        }

        return false;
    }

    private bool DetectFrequencyBandBeat(ref BeatData beatData)
    {
        float maxBandValue = 0f;
        int dominantBand = 0;

        for (int i = 0; i < frequencyBandCount; i++)
        {
            if (frequencyBands[i].normalizedValue > maxBandValue)
            {
                maxBandValue = frequencyBands[i].normalizedValue;
                dominantBand = i;
            }
        }

        if (maxBandValue > beatSensitivity * 0.5f)
        {
            beatData.dominantBand = dominantBand;
            beatData.bandValue = maxBandValue;
            beatData.confidence = maxBandValue;
            beatData.timestamp = Time.time;
            return true;
        }

        return false;
    }

    private bool DetectCombinedBeat(ref BeatData beatData)
    {
        bool energyBeat = DetectEnergyBasedBeat(ref beatData);
        bool spectralBeat = DetectSpectralFluxBeat(ref beatData);
        bool bandBeat = DetectFrequencyBandBeat(ref beatData);

        // Combine results with weighted scoring
        float score = 0f;
        if (energyBeat) score += 0.4f;
        if (spectralBeat) score += 0.3f;
        if (bandBeat) score += 0.3f;

        if (score >= 0.6f) // Require at least 60% agreement
        {
            beatData.confidence = score;
            beatData.timestamp = Time.time;
            return true;
        }

        return false;
    }

    private float CalculateEnergy()
    {
        float energy = 0f;
        for (int i = 0; i < sampleSize; i++)
        {
            energy += samples[i] * samples[i];
        }
        return energy;
    }

    private float CalculateSpectralFlux()
    {
        float flux = 0f;
        for (int i = 0; i < sampleSize; i++)
        {
            float diff = samples[i] - previousSamples[i];
            if (diff > 0)
            {
                flux += diff;
            }
        }
        return flux;
    }

    public float GetBandValue(int bandIndex)
    {
        if (bandIndex >= 0 && bandIndex < frequencyBandCount)
        {
            return frequencyBands[bandIndex].normalizedValue;
        }
        return 0f;
    }

    public float GetOverallVolume()
    {
        float volume = 0f;
        for (int i = 0; i < sampleSize; i++)
        {
            volume += samples[i];
        }
        return volume / sampleSize;
    }

    public void Reset()
    {
        energyHistory.Clear();
        spectralHistory.Clear();
        lastBeatTime = 0f;

        for (int i = 0; i < frequencyBandCount; i++)
        {
            frequencyBands[i].Reset();
        }
    }
}
