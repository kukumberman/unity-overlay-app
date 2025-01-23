using System;
using Cysharp.Threading.Tasks;

[Serializable]
public class ServerApi
{
    public string BaseUrl = "http://127.0.0.1:8000/";
    public string DeviceSpeechToText = "cpu";
    public string DeviceTextToSpeech = "cpu";

    public ServerApi() { }

    public async UniTask<SpeechToTextResponse> SpeechToTextAsync(SpeechToTextRequest body)
    {
        var uri = new Uri(new Uri(BaseUrl), string.Format("stt/{0}", DeviceSpeechToText));

        var response = await HttpUtility.Post<SpeechToTextRequest, SpeechToTextResponse>(uri, body);

        return response;
    }

    public async UniTask<TextToSpeechResponse> TextToSpeechAsync(TextToSpeechRequest body)
    {
        var uri = new Uri(new Uri(BaseUrl), string.Format("tts/{0}", DeviceTextToSpeech));

        var response = await HttpUtility.Post<TextToSpeechRequest, TextToSpeechResponse>(uri, body);

        return response;
    }
}
