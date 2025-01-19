using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ServerApi
{
    private readonly string _baseUrl;

    public ServerApi(string baseUrl)
    {
        _baseUrl = baseUrl;
    }

    public async UniTask<SpeechToTextResponse> SpeechToTextAsync(SpeechToTextRequest body)
    {
        var url = Path.Combine(_baseUrl, "stt/cpu");

        var jsonBody = MyJsonWrapper.SerializeToSnakeCase(body);

        using var request = UnityWebRequest.Post(url, jsonBody, "application/json");

        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException ex)
        {
            Debug.LogException(ex);
        }

        if (request.result == UnityWebRequest.Result.Success)
        {
            var json = request.downloadHandler.text;

            var data = MyJsonWrapper.DeserializeFromSnakeCase<SpeechToTextResponse>(json);

            return data;
        }

        return null;
    }
}
