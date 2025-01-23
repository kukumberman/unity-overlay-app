using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

[Serializable]
public class TextGenerationWebUiApi
{
    public string BaseUrl = "http://localhost:7860/";

    public TextGenerationWebUiApi() { }

    public async UniTask<ChatCompletionResponse> ChatCompletions(ChatCompletionRequest body)
    {
        var uri = new Uri(new Uri(BaseUrl), "/v1/chat/completions");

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
