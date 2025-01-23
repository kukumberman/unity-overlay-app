using System.Collections;
using System.Linq;
using UnityEngine;

public class SpeechToTextComponent : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    private SpeechDynamicTextBehaviour _dynamicText;

    [Header("Demo")]
    [SerializeField]
    private bool _playDemoOnAwake;

    [SerializeField]
    private KeyCode _demoKeycode = KeyCode.F1;

    [SerializeField]
    private AudioClip _demoClip;

    [SerializeField]
    private TextAsset _demoTextJsonAsset;

    [SerializeField]
    private bool _useLogging = false;

    private Coroutine _coroutine = null;

    private void Start()
    {
        _dynamicText.ClearText();

        if (_playDemoOnAwake)
        {
            PlayDemo();
        }
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(_demoKeycode))
        {
            PlayDemo();
        }
#endif
    }

    [ContextMenu(nameof(PlayDemo))]
    private void PlayDemo()
    {
        if (!Application.isEditor)
        {
            return;
        }

        var json = _demoTextJsonAsset.text;

        var stt = MyJsonWrapper.DeserializeJson<WhisperTranscribeResult>(json);

        _dynamicText.ClearText();

        SetPromptText(string.Empty);
        SetResponseText(stt.text);

        Play(_demoClip, stt);
    }

    public void SetPromptText(string value)
    {
        _dynamicText.SetPromptText(value);
    }

    public void SetResponseText(string value)
    {
        _dynamicText.SetResponseText(value);
    }

    public void Play(AudioClip clip, WhisperTranscribeResult stt)
    {
        _audioSource.clip = clip;
        _audioSource.Play();

        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
        }

        _coroutine = StartCoroutine(MyCoroutine(stt));
    }

    private IEnumerator MyCoroutine(WhisperTranscribeResult stt)
    {
        var words = stt.segments.SelectMany(x => x.words).ToArray();

        float startedAt = Time.time;
        float elapsed = 0;

        for (int i = 0; i < words.Length; i++)
        {
            var word = words[i];

            var initialDelay = word.start - elapsed;
            if (initialDelay > 0)
            {
                yield return new WaitForSeconds(initialDelay);
            }

            if (_useLogging)
            {
                var time = Time.time - startedAt;
                Debug.LogFormat("{0}: {1}", time, word.word);
            }

            _dynamicText.AppendWord(word.word);

            var wordDuration = word.end - word.start;
            yield return new WaitForSeconds(wordDuration);

            elapsed = word.end;
        }

        yield return new WaitForSeconds(1f);

        _dynamicText.ClearText();
    }
}

public class TextToSpeechRequest
{
    public string text;
}

public class TextToSpeechResponse
{
    public string audio_file_path;
}

public class SpeechToTextRequest
{
    public string audio_file_path;
    public bool word_timestamps;
    public string language;
}

public class SpeechToTextResponse
{
    public float elapsed_time;
    public WhisperTranscribeResult result;
}

public class WhisperTranscribeResult
{
    public class Word
    {
        public string word;
        public float start;
        public float end;
        public float probability;
    }

    public class Segment
    {
        public int id;
        public int seek;
        public float start;
        public float end;
        public string text;
        public int[] tokens;
        public float temperature;
        public float avg_logprob;
        public float compression_ratio;
        public float no_speech_prob;
        public Word[] words;
    }

    public string text;
    public Segment[] segments;
    public string language;
}
