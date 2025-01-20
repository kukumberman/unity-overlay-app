using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ChatManager : MonoBehaviour
{
    private const string ROLE_USER = "user";
    private const string ROLE_ASSISTANT = "assistant";

    [SerializeField]
    private ServerManager _server;

    [SerializeField]
    private string _chatMode = "chat";

    [SerializeField]
    private string _character = "UnityClient";

    private readonly List<ChatMessage> _chatHistory = new();

    private string _cacheDirectory;

    private void Awake()
    {
        _cacheDirectory = Path.Combine(Application.persistentDataPath, "cache");
    }

    public void ClearHistory()
    {
        _chatHistory.Clear();
    }

    public async UniTask DoChatWithAudio(AudioClip clip)
    {
        var audioFilePath = SaveMicrophoneClip(clip);

        Debug.LogFormat("[+] SaveAudio: {0}", audioFilePath);

        var data = await _server.SpeechToText(audioFilePath, false);

        if (data == null)
        {
            Debug.Log("[-] SpeechToText");
            return;
        }

        Debug.LogFormat("[+] SpeechToText: ({0} ms) - '{1}'", data.elapsed_time, data.result.text);

        await DoChatWithText(data.result.text);
    }

    public async UniTask DoChatWithText(string prompt)
    {
        _chatHistory.Add(new ChatMessage { role = ROLE_USER, content = prompt });

        var body = new ChatCompletionRequest
        {
            messages = _chatHistory,
            mode = _chatMode,
            character = _character,
            stream = false,
        };

        var response = await _server.ChatCompletion(body);

        if (response == null)
        {
            Debug.Log("[-] ChatResponse");
            return;
        }

        var message = response.choices[0].message;
        _chatHistory.Add(message);

        Debug.LogFormat("[+] ChatResponse: {0}", message.content);

        // todo: responseText to speech

        // todo: transcribe speech to text and display UI
    }

    private string SaveMicrophoneClip(AudioClip clip)
    {
        var baseDirectory = Path.Combine(_cacheDirectory, "Recordings");

        if (!Directory.Exists(baseDirectory))
        {
            Directory.CreateDirectory(baseDirectory);
        }

        var name = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
        var nameWithExt = string.Format("mic_{0}.wav", name);

        var path = Path.Combine(baseDirectory, nameWithExt);
        path = Path.GetFullPath(path);

        SavWav.Save(path, clip);

        Destroy(clip);

        return path;
    }
}
