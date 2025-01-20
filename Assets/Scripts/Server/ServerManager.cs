using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerManager : MonoBehaviour
{
    [Header("Custom")]
    [SerializeField]
    private string _baseUrl = "http://127.0.0.1:8000/";

    [SerializeField]
    private string _speechLanguage = "english";

    [Header("oobabooga/text-generation-webui (openai)")]
    [SerializeField]
    private string _anotherBaseUrl = "http://localhost:7860/";

    private ServerApi _api;
    private TextGenerationWebUiApi _anotherApi;

    private void Awake()
    {
        _api = new ServerApi(_baseUrl);
        _anotherApi = new TextGenerationWebUiApi(_anotherBaseUrl);
    }

    public UniTask<SpeechToTextResponse> SpeechToText(string audioFilePath, bool wordTimestamps)
    {
        return _api.SpeechToTextAsync(
            new SpeechToTextRequest
            {
                audio_file_path = audioFilePath,
                word_timestamps = wordTimestamps,
                language = SpeechLanguageSanitized(),
            }
        );
    }

    public async UniTask<ChatCompletionResponse> ChatCompletion(ChatCompletionRequest body)
    {
        var response = await _anotherApi.ChatCompletions(body);

        return response;
    }

    private string SpeechLanguageSanitized()
    {
        var value = _speechLanguage ?? _speechLanguage.Trim();

        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        return value;
    }
}
