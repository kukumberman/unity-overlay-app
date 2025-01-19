using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerManager : MonoBehaviour
{
    [SerializeField]
    private string _baseUrl = "http://127.0.0.1:8000/";

    private ServerApi _api;

    private void Awake()
    {
        _api = new ServerApi(_baseUrl);
    }

    public UniTask<SpeechToTextResponse> SpeechToText(string audioFilePath, bool wordTimestamps)
    {
        return _api.SpeechToTextAsync(
            new SpeechToTextRequest
            {
                audioFilePath = audioFilePath,
                wordTimestamps = wordTimestamps
            }
        );
    }
}
