using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public static class HttpUtility
{
    public static async UniTask<TResponse> Post<TBody, TResponse>(Uri uri, TBody body)
        where TResponse : class
    {
        var jsonBody = JsonConvert.SerializeObject(body);

        using var request = UnityWebRequest.Post(uri, jsonBody, "application/json");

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
            var data = JsonConvert.DeserializeObject<TResponse>(json);

            return data;
        }
        catch (Exception ex)
        {
            Debug.LogError(json);
            Debug.LogException(ex);

            return null;
        }
    }
}
