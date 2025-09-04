# 🎵 Music Analyzer for Unity

A comprehensive real-time audio analysis and visualization system for Unity that provides beat detection, frequency analysis, and dynamic spectrum visualization.

## ✨ Features

### 🎯 **Real-time Beat Detection**
- **Multiple Detection Methods**: Energy-based, Spectral Flux, Frequency Band, and Combined approaches
- **Beat Classification**: Automatic detection of Kick, Snare, HiHat, Bass, Melody, Percussion, and Vocal beats
- **Confidence Scoring**: Each detected beat includes confidence levels and intensity ratings
- **BPM Analysis**: Automatic tempo detection and beat timing prediction

### 📊 **Advanced Spectrum Visualization**
- **Logarithmic Frequency Mapping**: Matches human hearing perception (20Hz - 20kHz)
- **Adaptive Scaling**: Automatically adjusts to different audio content
- **Dynamic Range Compression**: Makes quieter frequencies more visible
- **Frequency Band Grouping**: Reduces noise and provides cleaner visualization
- **Rainbow Color Support**: Optional colorful spectrum display
- **Performance Optimized**: Configurable frame rate and efficient rendering

### 🎚️ **Frequency Analysis**
- **8-Band Frequency Analysis**: Real-time frequency band monitoring
- **Smoothing & Buffering**: Advanced signal processing for stable visualization
- **Normalized Values**: Consistent scaling across different audio sources
- **History Tracking**: Maintains frequency history for trend analysis

## 🚀 Quick Start

### 1. Setup
1. Add the `AudioAnalyzer` component to a GameObject in your scene
2. Assign an `AudioSource` with your music to the analyzer
3. Add the `SpectrumVisualization` component for visual feedback
4. Configure the settings in the Inspector

### 2. Basic Usage
```csharp
// Get reference to the analyzer
AudioAnalyzer analyzer = FindObjectOfType<AudioAnalyzer>();

// Subscribe to beat detection events
analyzer.OnBeatDetected += OnBeatDetected;

// Get frequency band values
float bassLevel = analyzer.GetBandValue(0); // Bass frequencies
float overallVolume = analyzer.GetOverallVolume();
```

### 3. Beat Detection Event Handler
```csharp
private void OnBeatDetected(BeatData beatData)
{
    Debug.Log($"Beat detected: {beatData.type} with {beatData.confidence:F2} confidence");
    
    // React to different beat types
    switch (beatData.type)
    {
        case BeatType.Kick:
            // Trigger kick drum effects
            break;
        case BeatType.Snare:
            // Trigger snare effects
            break;
        // ... handle other beat types
    }
}
```

## 📋 Components

### 🎵 AudioAnalyzer
The core component that performs real-time audio analysis.

#### **Audio Settings**
- `AudioSource`: The audio source to analyze
- `Sample Size`: FFT sample size (default: 1024)
- `FFT Window`: Window function for FFT (BlackmanHarris recommended)

#### **Beat Detection**
- `Detection Method`: Choose between Energy, Spectral Flux, Frequency Band, or Combined
- `Beat Sensitivity`: Higher values = more sensitive detection
- `Beat Cooldown`: Minimum time between beat detections

#### **Frequency Bands**
- `Frequency Band Count`: Number of frequency bands (default: 8)
- `Energy Threshold`: Threshold for energy-based detection
- `Spectral Threshold`: Threshold for spectral flux detection

### 🎨 SpectrumVisualization
Creates dynamic spectrum bar visualizations.

#### **Master Settings**
- `Enable Spectrum Visualization`: Toggle the entire system
- `Spectrum Container`: Parent transform for bars
- `Spectrum Bar Prefab`: Optional custom bar prefab
- `Refresh`: Recreate bars with new settings

#### **Visual Settings**
- `Spectrum Color`: Base color for bars
- `Use Rainbow Colors`: Enable colorful spectrum
- `Fit In View`: Automatically fit bars to camera view
- `Use Logarithmic Scale`: Apply logarithmic scaling to bar heights

#### **Bar Control**
- `Bar Height`: Base height multiplier
- `Bar Amplitude`: Amplitude scaling factor
- `Min Bar Height`: Minimum visible bar height
- `Bar Width`: Width of individual bars
- `Bar Gap`: Spacing between bars
- `Allow Overlap`: Whether bars can overlap

#### **Frequency Mapping**
- `Use Logarithmic Frequency Mapping`: Distribute frequencies logarithmically
- `Min/Max Frequency`: Frequency range to display (20Hz - 20kHz)
- `Frequency Bands`: Number of frequency bands to group

#### **Scaling & Compression**
- `Use Dynamic Range Compression`: Compress dynamic range for better visibility
- `Compression Ratio`: Amount of compression (1-10)
- `Use Adaptive Scaling`: Auto-adjust to current audio levels
- `Scaling Smoothing`: Smoothing factor for scaling changes

## 🎛️ Configuration Guide

### For Electronic Music
```csharp
// Recommended settings for EDM/Electronic
detectionMethod = BeatDetectionMethod.Combined;
beatSensitivity = 1.2f;
frequencyBandCount = 8;
useLogarithmicFrequencyMapping = true;
compressionRatio = 2.5f;
```

### For Rock/Metal
```csharp
// Recommended settings for Rock/Metal
detectionMethod = BeatDetectionMethod.EnergyBased;
beatSensitivity = 1.5f;
frequencyBandCount = 8;
useDynamicRangeCompression = true;
compressionRatio = 3.0f;
```

### For Classical/Orchestral
```csharp
// Recommended settings for Classical
detectionMethod = BeatDetectionMethod.SpectralFlux;
beatSensitivity = 0.8f;
frequencyBandCount = 16;
useAdaptiveScaling = true;
scalingSmoothing = 0.9f;
```

## 📊 Data Structures

### BeatData
Contains comprehensive information about detected beats:
```csharp
public class BeatData
{
    public float timestamp;        // When the beat occurred
    public float confidence;       // Detection confidence (0-1)
    public BeatType type;          // Type of beat detected
    public BeatIntensity intensity; // Beat intensity level
    public float energy;           // Energy level at beat time
    public float spectralFlux;     // Spectral flux value
    public int dominantBand;       // Most active frequency band
    public float bandValue;        // Value of dominant band
    public float overallVolume;    // Overall audio volume
    public float bpm;              // Detected BPM
    public float timeToNextBeat;   // Predicted time to next beat
    public int beatNumber;         // Sequential beat number
}
```

### FrequencyBandData
Manages individual frequency band analysis:
```csharp
public class FrequencyBandData
{
    public float rawValue;         // Raw frequency value
    public float smoothedValue;    // Smoothed over time
    public float normalizedValue;  // Normalized (0-1)
    public float bufferValue;      // Buffered peak value
    public float frequencyRange;   // Frequency range covered
    public float centerFrequency;  // Center frequency of band
}
```

## 🎯 Beat Detection Methods

### 1. **Energy-Based Detection**
- Analyzes overall audio energy
- Good for detecting strong beats (kick drums)
- Works well with bass-heavy music

### 2. **Spectral Flux Detection**
- Detects changes in frequency spectrum
- Excellent for melodic and harmonic changes
- Great for classical and ambient music

### 3. **Frequency Band Detection**
- Monitors specific frequency ranges
- Good for detecting different instrument types
- Useful for complex arrangements

### 4. **Combined Detection**
- Uses all three methods with weighted scoring
- Most robust for varied music types
- Requires 60% agreement across methods

## 🎨 Visualization Features

### **Logarithmic Frequency Distribution**
- Matches human hearing perception
- More bars in lower frequencies (where most music content is)
- Better representation of musical content

### **Adaptive Scaling**
- Automatically adjusts to current audio levels
- No need to manually tweak amplitude settings
- Works with any music genre or volume level

### **Dynamic Range Compression**
- Makes quieter frequencies more visible
- Compresses the dynamic range for better visualization
- Configurable compression ratio

### **Smoothing & Performance**
- Configurable frame rate (default: 30 FPS)
- Smooth transitions between frames
- Efficient rendering with optimized bar count

## 🔧 Advanced Usage

### Custom Beat Reactions
```csharp
private void OnBeatDetected(BeatData beatData)
{
    // Create different effects based on beat type and intensity
    if (beatData.type == BeatType.Kick && beatData.intensity == BeatIntensity.High)
    {
        // Strong kick drum - trigger camera shake
        CameraShake.Instance.Shake(0.5f, 0.3f);
    }
    
    if (beatData.confidence > 0.8f)
    {
        // High confidence beat - trigger particle effects
        ParticleSystem.Emit(50);
    }
}
```

### Frequency-Based Effects
```csharp
void Update()
{
    AudioAnalyzer analyzer = FindObjectOfType<AudioAnalyzer>();
    
    // Get frequency band values
    float bass = analyzer.GetBandValue(0);      // 0-250Hz
    float lowMid = analyzer.GetBandValue(1);    // 250-500Hz
    float mid = analyzer.GetBandValue(2);       // 500-2000Hz
    float high = analyzer.GetBandValue(3);      // 2000-4000Hz
    
    // Use for lighting effects
    Light.intensity = bass * 2f;
    Light.color = Color.Lerp(Color.red, Color.blue, high);
}
```

## 🎮 Integration Examples

### Rhythm Game Integration
```csharp
public class RhythmGameController : MonoBehaviour
{
    private AudioAnalyzer analyzer;
    private Queue<BeatData> upcomingBeats = new Queue<BeatData>();
    
    void Start()
    {
        analyzer = FindObjectOfType<AudioAnalyzer>();
        analyzer.OnBeatDetected += OnBeatDetected;
    }
    
    private void OnBeatDetected(BeatData beatData)
    {
        // Predict next beat timing
        float nextBeatTime = beatData.timestamp + (60f / beatData.bpm);
        upcomingBeats.Enqueue(beatData);
        
        // Spawn note for player to hit
        SpawnNote(nextBeatTime);
    }
}
```

### Visual Effects Integration
```csharp
public class MusicVisualEffects : MonoBehaviour
{
    public ParticleSystem particles;
    public Light[] lights;
    
    void Update()
    {
        AudioAnalyzer analyzer = FindObjectOfType<AudioAnalyzer>();
        
        // Sync particle emission to bass
        float bassLevel = analyzer.GetBandValue(0);
        var emission = particles.emission;
        emission.rateOverTime = bassLevel * 100f;
        
        // Sync light intensity to overall volume
        float volume = analyzer.GetOverallVolume();
        foreach (var light in lights)
        {
            light.intensity = volume * 2f;
        }
    }
}
```

## 🐛 Troubleshooting

### Common Issues

**Q: The spectrum visualization is too sensitive/not sensitive enough**
A: Adjust the `Beat Sensitivity` in AudioAnalyzer or `Compression Ratio` in SpectrumVisualization

**Q: Higher frequencies aren't showing up**
A: Enable `Use Logarithmic Frequency Mapping` and `Use Dynamic Range Compression`

**Q: Beat detection is inconsistent**
A: Try different `Detection Methods` or adjust `Beat Cooldown` and `Beat Sensitivity`

**Q: Performance issues**
A: Reduce `Frequency Bands` count or lower the `Frame Rate` in SpectrumVisualization

### Performance Tips
- Use fewer frequency bands for better performance
- Lower the frame rate if visualization isn't critical
- Disable rainbow colors for better performance
- Use `Fit In View` to automatically optimize bar positioning

## 📝 License

This project is open source and available under the MIT License.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues for bugs and feature requests.

## 📞 Support

For questions, bugs, or feature requests, please open an issue on the project repository.

