using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerManager : MonoBehaviour
{
    [Header("Custom")]
    [SerializeField]
    private ServerApi _api;

    [SerializeField]
    private string _speechLanguage = "english";

    [Header("oobabooga/text-generation-webui (openai)")]
    [SerializeField]
    private TextGenerationWebUiApi _anotherApi;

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

    public async UniTask<TextToSpeechResponse> TextToSpeech(string text)
    {
        var body = new TextToSpeechRequest { text = text };

        var response = await _api.TextToSpeechAsync(body);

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
