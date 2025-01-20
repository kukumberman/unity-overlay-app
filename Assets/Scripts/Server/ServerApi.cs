using System;
using Cysharp.Threading.Tasks;

public class ServerApi
{
    private readonly string _baseUrl;
    private readonly Uri _baseUri;

    public ServerApi(string baseUrl)
    {
        _baseUrl = baseUrl;
        _baseUri = new Uri(_baseUrl);
    }

    public async UniTask<SpeechToTextResponse> SpeechToTextAsync(SpeechToTextRequest body)
    {
        var uri = new Uri(_baseUri, "stt/cpu");

        var response = await HttpUtility.Post<SpeechToTextRequest, SpeechToTextResponse>(uri, body);

        return response;
    }
}
