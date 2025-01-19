using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class WebService101soundboards
{
    private static readonly string URL_FORMAT =
        "https://www.101soundboards.com/api/v1/boards/{0}/tts_phrase";

    private string _currentCookie;

    public string Cookie => _currentCookie;

    public void ClearCookie()
    {
        _currentCookie = string.Empty;
    }

    public async UniTask<bool> ScheduleTtsPhrase(
        string soundBoard,
        string phraseText,
        bool gptRequested
    )
    {
        var url = string.Format(URL_FORMAT, soundBoard);

        var body = new JObject { ["phrase_text"] = phraseText, ["gpt_requested"] = gptRequested };
        var bodyJson = body.ToString();

        using var request = UnityWebRequest.Post(url, bodyJson, "application/json");

        if (!string.IsNullOrEmpty(_currentCookie))
        {
            request.SetRequestHeader("cookie", _currentCookie);
        }

        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException ex)
        {
            Debug.LogException(ex);

            return false;
        }

        _currentCookie = request.GetResponseHeader("Set-Cookie");

        return true;
    }

    public async UniTask<TextToSpeechEntry[]> GetMe()
    {
        using var request = UnityWebRequest.Get("https://www.101soundboards.com/api/v1/tts/me");

        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException ex)
        {
            Debug.LogException(ex);

            return null;
        }

        var json = request.downloadHandler.text;

        try
        {
            var entries = JsonConvert.DeserializeObject<TextToSpeechEntry[]>(json);

            return entries;
        }
        catch (Exception ex)
        {
            Debug.LogError(json);
            Debug.LogException(ex);

            return null;
        }
    }
}
