using UnityEngine;
using System.Collections.Generic;

public class SpectrumVisualization : MonoBehaviour
{
    [Header("Master Settings")]
    [Tooltip("Enable or disable spectrum visualization")]
    public bool enableSpectrumVisualization = true;
    [Tooltip("Container for spectrum bars (if null, a new GameObject will be created)")]
    public Transform spectrumContainer;
    [Tooltip("Prefab for individual spectrum bars (if null, bars will be created programmatically)")]
    public GameObject spectrumBarPrefab;
    [Tooltip("Recreate the spectrum bars with new settings")]
    public bool refresh = false;

    [Header("Spectrum Settings")]
    public Color spectrumColor = Color.cyan;
    [Tooltip("Use rainbow colors for spectrum bars")]
    public bool useRainbowColors = false;
    [Tooltip("Fit the spectrum within the camera view")]
    public bool fitInView = true;
    [Tooltip("Automatically calculate left offset based on screen size")]
    public bool calculateLeftOffset = true;
    [Tooltip("Left offset for positioning bars")]
    public float leftOffset = 0f;
    [Tooltip("Main camera for screen size calculations")]
    public Camera mainCamera = null;
    [Tooltip("Use logarithmic scale for bar heights")]
    public bool useLogarithmicScale = true;
    [Tooltip("Frame rate for updating the spectrum visualization")]
    public float frameRate = 30f;

    [Header("Bar Control")]
    [Tooltip("Base height of each bar")]
    public float barHeight = 1f;
    [Tooltip("Amplitude multiplier for bar heights")]
    public float barAmplitude = 250f;
    [Tooltip("Minimum height of each bar")]
    public float minBarHeight = 2f;
    [Tooltip("Width of each bar (as a fraction of screen width)")]
    public float barWidth = 20f;
    [Tooltip("Gap between bars (as a fraction of bar width)")]
    public float barGap = 0.25f;
    [Tooltip("Allow bars to overlap over each other, if not always ensure {bar gap} space between bars")]
    public bool allowOverlap = false;

    [Header("Frequency Mapping")]
    [Tooltip("Use logarithmic frequency distribution (recommended for music)")]
    public bool useLogarithmicFrequencyMapping = true;
    [Tooltip("Minimum frequency to display (Hz)")]
    public float minFrequency = 20f;
    [Tooltip("Maximum frequency to display (Hz)")]
    public float maxFrequency = 20000f;
    [Tooltip("Number of frequency bands to group samples into")]
    public int frequencyBands = 64;

    [Header("Scaling & Compression")]
    [Tooltip("Apply dynamic range compression to make quieter frequencies more visible")]
    public bool useDynamicRangeCompression = true;
    [Tooltip("Compression ratio (higher = more compression)")]
    [Range(1f, 10f)]
    public float compressionRatio = 2.25f;
    [Tooltip("Adaptive scaling based on current audio content")]
    public bool useAdaptiveScaling = true;
    [Tooltip("Smoothing factor for adaptive scaling")]
    [Range(0.1f, 1f)]
    public float scalingSmoothing = 0.8f;

    // Private Fields
    private AudioAnalyzer audioAnalyzer;
    private List<GameObject> spectrumBars;
    private float[] frequencyBandValues;
    private float[] smoothedBandValues;
    private float adaptiveScaleFactor = 1f;
    private float maxObservedValue = 0f;

    private void Awake()
    {
        audioAnalyzer = FindObjectOfType<AudioAnalyzer>();
        InitializeSpectrum();
    }

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        CalculateLeftOffset();
    }

    private void CalculateLeftOffset()
    {
        if (mainCamera == null) return;
        if (!calculateLeftOffset) return;

        float screenHeight = 2f * mainCamera.orthographicSize;
        float screenWidth = screenHeight * mainCamera.aspect;
        leftOffset = -screenWidth / 2;
    }

    private void InitializeSpectrum()
    {
        if (spectrumContainer == null)
        {
            GameObject container = new GameObject("SpectrumContainer");
            container.transform.SetParent(transform);
            spectrumContainer = container.transform;
        }

        spectrumBars = new List<GameObject>();
        frequencyBandValues = new float[frequencyBands];
        smoothedBandValues = new float[frequencyBands];

        if (audioAnalyzer != null)
        {
            audioAnalyzer.OnSpectrumUpdated += OnSpectrumUpdated;
        }
    }

    private void Update()
    {
        if (audioAnalyzer == null || !enableSpectrumVisualization) return;
        if (Time.frameCount % Mathf.Max(1, Mathf.RoundToInt(60f / frameRate)) != 0) return;

        if (refresh)
        {
            foreach (var bar in spectrumBars)
            {
                Destroy(bar);
            }
            spectrumBars.Clear();

            frequencyBandValues = new float[frequencyBands];
            smoothedBandValues = new float[frequencyBands];
            adaptiveScaleFactor = 1f;
            maxObservedValue = 0f;

            refresh = false;
            CalculateLeftOffset();
        }

        UpdateSpectrumVisualization();
    }

    private void UpdateSpectrumVisualization()
    {
        if (!enableSpectrumVisualization || audioAnalyzer.samples == null) return;

        CalculateFrequencyBands();
        if (useAdaptiveScaling)
        {
            UpdateAdaptiveScaling();
        }

        int barCount = Mathf.Min(frequencyBands);
        int index = 0;

        while (spectrumBars.Count < barCount)
        {
            CreateSpectrumBar(index);
            index++;
        }

        for (int i = 0; i < barCount; i++)
        {
            if (i >= spectrumBars.Count)
            {
                break;
            }

            float value = smoothedBandValues[i];
            GameObject bar = spectrumBars[i];
            bar.transform.localScale = CalculateScale(bar, value);
            bar.transform.localPosition = CalculatePosition(bar, i, barCount);
        }
    }

    private void CalculateFrequencyBands()
    {
        if (audioAnalyzer.samples == null) return;

        int sampleCount = audioAnalyzer.samples.Length;
        float sampleRate = AudioSettings.outputSampleRate;

        for (int i = 0; i < frequencyBands; i++)
        {
            frequencyBandValues[i] = 0f;
        }

        for (int i = 0; i < frequencyBands; i++)
        {
            float bandStart, bandEnd;

            if (useLogarithmicFrequencyMapping)
            {
                // Logarithmic frequency distribution
                float logMin = Mathf.Log10(minFrequency);
                float logMax = Mathf.Log10(maxFrequency);
                float logRange = logMax - logMin;

                bandStart = Mathf.Pow(10, logMin + (logRange * i / frequencyBands));
                bandEnd = Mathf.Pow(10, logMin + (logRange * (i + 1) / frequencyBands));
            }
            else
            {
                // Linear frequency distribution
                float freqRange = maxFrequency - minFrequency;
                bandStart = minFrequency + (freqRange * i / frequencyBands);
                bandEnd = minFrequency + (freqRange * (i + 1) / frequencyBands);
            }

            // Convert frequency range to sample indices
            int startIndex = Mathf.FloorToInt((bandStart / (sampleRate / 2)) * sampleCount);
            int endIndex = Mathf.FloorToInt((bandEnd / (sampleRate / 2)) * sampleCount);

            startIndex = Mathf.Clamp(startIndex, 0, sampleCount - 1);
            endIndex = Mathf.Clamp(endIndex, startIndex, sampleCount - 1);

            // Average the samples in this frequency band
            float sum = 0f;
            int count = 0;
            for (int j = startIndex; j <= endIndex; j++)
            {
                sum += audioAnalyzer.samples[j];
                count++;
            }

            if (count > 0)
            {
                frequencyBandValues[i] = sum / count;
            }
        }

        if (useDynamicRangeCompression)
        {
            ApplyDynamicRangeCompression();
        }

        SmoothBandValues();
    }

    private void ApplyDynamicRangeCompression()
    {
        for (int i = 0; i < frequencyBands; i++)
        {
            float value = frequencyBandValues[i];
            if (value > 0f)
            {
                float compressed = Mathf.Pow(value, 1f / compressionRatio);
                frequencyBandValues[i] = compressed;
            }
        }
    }

    private void SmoothBandValues()
    {
        for (int i = 0; i < frequencyBands; i++)
        {
            smoothedBandValues[i] = Mathf.Lerp(smoothedBandValues[i], frequencyBandValues[i], scalingSmoothing);
        }
    }

    private void UpdateAdaptiveScaling()
    {
        float currentMax = 0f;
        for (int i = 0; i < frequencyBands; i++)
        {
            if (frequencyBandValues[i] > currentMax)
            {
                currentMax = frequencyBandValues[i];
            }
        }

        if (currentMax > maxObservedValue)
        {
            maxObservedValue = currentMax;
        }

        if (maxObservedValue > 0f)
        {
            float targetScale = 1f / maxObservedValue;
            adaptiveScaleFactor = Mathf.Lerp(adaptiveScaleFactor, targetScale, scalingSmoothing * 0.1f);
        }
    }

    private Vector3 CalculateScale(GameObject bar, float value)
    {
        Vector3 scale = bar.transform.localScale;

        float scaledValue = value * adaptiveScaleFactor;

        if (useLogarithmicScale && scaledValue > 0f)
        {
            scaledValue = Mathf.Log10(scaledValue + 1);
        }

        scale.y = scaledValue * (barHeight * barAmplitude);
        scale.y = Mathf.Max(scale.y, minBarHeight);

        return scale;
    }

    private Vector3 CalculatePosition(GameObject bar, int index, int barCount)
    {
        Vector3 position = bar.transform.localPosition;

        var newX = barGap * index;
        float screenHeight = 2f * mainCamera.orthographicSize;
        var newY = -screenHeight / 2;

        if (fitInView)
        {
            float screenWidth = screenHeight * mainCamera.aspect;
            barGap = screenWidth / barCount;

            newX = (barGap * index) - (screenWidth / 2) + ((barGap / 2));
        }
        else
        {
            newX += leftOffset;

        }

        if (!allowOverlap)
        {
            newX += index * (barWidth / 100f);
        }

        position.x = newX;
        position.y = newY;

        return position;
    }

    private void CreateSpectrumBar(int index)
    {
        GameObject bar = new GameObject($"SpectrumBar_{spectrumBars.Count}");
        bar.transform.SetParent(spectrumContainer);

        SpriteRenderer renderer = bar.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateBarSprite();
        renderer.color = GetBarColor(index);

        bar.transform.localScale = new Vector3(barWidth, 1f, 1f);

        spectrumBars.Add(bar);
    }

    private Color GetBarColor(int index)
    {
        if (useRainbowColors)
        {
            float hue = (float)index / frequencyBands;
            return Color.HSVToRGB(hue, 1f, 1f);
        }
        else
        {
            return spectrumColor;
        }
    }

    private Sprite CreateBarSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0));
    }

    private void OnSpectrumUpdated(float[] spectrum)
    {
        // Callback on spectrum update, currently unused 
    }

    private void OnDestroy()
    {
        if (audioAnalyzer != null)
        {
            audioAnalyzer.OnSpectrumUpdated -= OnSpectrumUpdated;
        }
    }
}
