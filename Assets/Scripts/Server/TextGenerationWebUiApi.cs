using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class TextGenerationWebUiApi
{
    private readonly string _baseUrl;
    private readonly Uri _baseUri;

    public TextGenerationWebUiApi(string baseUrl)
    {
        _baseUrl = baseUrl;
        _baseUri = new Uri(_baseUrl);
    }

    public async UniTask<ChatCompletionResponse> ChatCompletions(ChatCompletionRequest body)
    {
        var uri = new Uri(_baseUri, "/v1/chat/completions");

        var response = await HttpUtility.Post<ChatCompletionRequest, ChatCompletionResponse>(
            uri,
            body
        );

        return response;
    }
}

public class ChatCompletionRequest
{
    public List<ChatMessage> messages;
    public string mode;
    public string character;
    public bool stream;
}

public class ChatCompletionResponse
{
    public class Choice
    {
        public int index;
        public string finish_reason;
        public ChatMessage message;
    }

    public string id;
    public ulong created;
    public string model;
    public Choice[] choices;
}

public class ChatMessage
{
    public string role;
    public string content;
}
