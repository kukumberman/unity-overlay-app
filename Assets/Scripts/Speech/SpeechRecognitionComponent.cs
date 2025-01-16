using System.IO;
using UnityEngine;
using UnityEngine.Windows.Speech;

// https://www.youtube.com/watch?v=GHc9RF258VA&ab_channel=PeerPlay
// https://medium.com/@louisvanhove/microphone-input-has-never-been-easier-in-unity-no-library-no-plugins-366062e7c74a

// https://www.youtube.com/watch?v=29vyEOgsW8s&ab_channel=DapperDino
// https://learn.microsoft.com/en-us/windows/mixed-reality/develop/unity/voice-input-in-unity

// Savitzky-Golay filter
// Kalman Filter

public class SpeechRecognitionComponent : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    private AudioSource _microphoneAudioSource;

    [SerializeField]
    private LineRenderer _lineRenderer;

    [SerializeField]
    private float _loudnessMultiplier = 1;

    [SerializeField]
    private bool _useLoudnessMinFilter = false;

    [SerializeField]
    private float _loundessMinLevel;

    [Header("Plotting")]
    [SerializeField]
    private int _timesPerSecond = 5;

    [SerializeField]
    private int _positionsCount = 100;

    [Header("Microphine")]
    [SerializeField]
    private bool _useMicrophone;

    [SerializeField]
    private int _microphoneIndex = 0;

    [Header("Speech")]
    [SerializeField]
    private ConfidenceLevel _confidenceLevel;

    [SerializeField]
    private string[] _keywords;

    private const int samplesCount = 256;
    private readonly float[] _samples = new float[samplesCount];
    private readonly float[] _valemSamples = new float[64];

    private float _loudness = 0;

    private string _currentMicrophone = null;
    private AudioClip _microphoneAudioClip;

    private AudioSource _activeAudioSource;

    private Camera _camera;
    private float _right = 0;
    private Vector3[] _positions;

    private float _nextTime = 0;

    private KeywordRecognizer _keywordRecognizer;

    private void Awake()
    {
        Application.targetFrameRate = 60;

        for (int i = 0; i < Microphone.devices.Length; i++)
        {
            string item = Microphone.devices[i];
            Debug.LogFormat("{0}: {1}", i, item);
        }

        Debug.Log(AudioSettings.outputSampleRate);

        _camera = Camera.main;

        CreateInitialPositions();

        _keywordRecognizer = new KeywordRecognizer(_keywords, _confidenceLevel);
    }

    private void OnEnable()
    {
        _audioSource.enabled = false;
        _microphoneAudioSource.enabled = false;

        _activeAudioSource = _useMicrophone ? _microphoneAudioSource : _audioSource;
        _activeAudioSource.enabled = true;

        if (_useMicrophone)
        {
            StartMicrophone();
        }

        _keywordRecognizer.Start();
        _keywordRecognizer.OnPhraseRecognized += KeywordRecognizer_OnPhraseRecognized;
    }

    private void OnDisable()
    {
        _keywordRecognizer.OnPhraseRecognized -= KeywordRecognizer_OnPhraseRecognized;
        _keywordRecognizer.Stop();

        StopMicrophone();

        if (_microphoneAudioClip != null)
        {
            Destroy(_microphoneAudioClip);

            _microphoneAudioClip = null;
        }
    }

    private void Update()
    {
        _loudness = GetAudioSourceVolume();
        //_loudness = ValemGetAudioSourceLoudness();

        _loudness *= _loudnessMultiplier;

        if (_useLoudnessMinFilter && _loudness < _loundessMinLevel)
        {
            _loudness = 0;
        }

        UpdatePositionsIfNeeded();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            var newClip = AudioUtility.TrimAudioClip(_activeAudioSource.clip, 0, 10);

            var path = Path.Combine(Application.dataPath, "..", "Recordings", "test.wav");
            SavWav.Save(path, newClip);

            Destroy(newClip);
            Debug.Log(path);
        }
    }

    private void KeywordRecognizer_OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log(args.text);
    }

    private void StartMicrophone()
    {
        _currentMicrophone = Microphone.devices[_microphoneIndex];
        _microphoneAudioClip = Microphone.Start(
            _currentMicrophone,
            true,
            60,
            AudioSettings.outputSampleRate
        );

        _activeAudioSource.clip = _microphoneAudioClip;
        _activeAudioSource.Play();
    }

    private void StopMicrophone()
    {
        if (_currentMicrophone != null)
        {
            Microphone.End(_currentMicrophone);
        }
    }

    private void CreateInitialPositions()
    {
        var bottomLeft = _camera.ViewportToWorldPoint(new Vector3(0, 0));
        var topRight = _camera.ViewportToWorldPoint(new Vector3(1, 1));

        _right = topRight.x;

        _positions = new Vector3[_positionsCount];

        for (int i = 0; i < _positions.Length; i++)
        {
            var t01 = (float)i / _positions.Length;

            var pos = Vector3.zero;
            pos.x = Mathf.Lerp(bottomLeft.x, topRight.x, t01);

            _positions[i] = pos;
        }

        _lineRenderer.positionCount = _positions.Length;
        _lineRenderer.SetPositions(_positions);
    }

    private void UpdatePositionsIfNeeded()
    {
        if (Time.time > _nextTime)
        {
            var step = 1f / _timesPerSecond;
            _nextTime = Time.time + step;

            UpdatePositionsNow();
        }
    }

    private void UpdatePositionsNow()
    {
        var position = new Vector3(_right, _loudness, 0);

        var lastIndex = _positions.Length - 1;
        _positions[lastIndex] = position;

        for (int i = 0, length = _positions.Length - 1; i < length; i++)
        {
            var pos = _positions[i];
            var nextPos = _positions[i + 1];

            var newPos = pos;
            newPos.y = nextPos.y;

            _positions[i] = newPos;
        }

        _lineRenderer.SetPositions(_positions);
    }

    private float GetAudioSourceVolume()
    {
        _activeAudioSource.GetOutputData(_samples, 0);

        float sum = 0f;

        for (int i = 0; i < _samples.Length; i++)
        {
            sum += _samples[i] * _samples[i];
        }

        float rmsValue = Mathf.Sqrt(sum / _samples.Length);
        return rmsValue;
    }

    private float ValemGetAudioSourceLoudness()
    {
        return ValemGetAudioClipLoudness(_activeAudioSource.clip, _activeAudioSource.timeSamples);
    }

    private float ValemGetAudioClipLoudness(AudioClip clip, int position)
    {
        // https://www.youtube.com/watch?v=dzD0qP8viLw&ab_channel=ValemTutorials
        // https://www.youtube.com/watch?v=GAHMreCT4SY&ab_channel=DanPos

        var length = _valemSamples.Length;

        var startPosition = position - _valemSamples.Length;

        if (startPosition < 0)
        {
            return 0f;
        }

        if (!clip.GetData(_valemSamples, startPosition))
        {
            return 0f;
        }

        var total = 0f;

        for (int i = 0; i < length; i++)
        {
            total += Mathf.Abs(_valemSamples[i]);
        }

        return total / length;
    }
}
