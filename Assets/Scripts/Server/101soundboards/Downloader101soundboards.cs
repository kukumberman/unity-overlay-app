using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class Downloader101soundboards
{
    private DateTime _startedAt;
    private DateTime _finishedAt;

    private readonly WebService101soundboards _service = new();

    private readonly string _boardId;

    public string Session => _service.Cookie;

    public Downloader101soundboards(string boardId)
    {
        _boardId = boardId;
    }

    public void ClearSession()
    {
        _service.ClearCookie();
    }

    public int Elapsed => (int)(_finishedAt - _startedAt).TotalMilliseconds;

    public async UniTask<AudioClip> TextToSpeech(string text)
    {
        _startedAt = DateTime.Now;

        var scheduled = await _service.ScheduleTtsPhrase(_boardId, text, false);

        if (!scheduled)
        {
            return null;
        }

        await UniTask.WaitForSeconds(1, true);

        const int RETRY_DELAY = 2;

        int retry = 0;

        while (true)
        {
            Debug.LogFormat("Download attempt: {0}", retry);
            retry += 1;

            var entries = await _service.GetMe();

            if (entries == null || entries.Length == 0)
            {
                return null;
            }

            if (entries[0].sound == null)
            {
                await UniTask.WaitForSeconds(RETRY_DELAY, true);

                continue;
            }

            var sound = entries[0].sound;

            var url = "https://www.101soundboards.com" + sound.sound_file_url;
            Debug.Log(url);

            var audioClip = await DownloadAudioClip(url);
            _finishedAt = DateTime.Now;

            audioClip.name = sound.id.ToString();

            return audioClip;
        }
    }

    public async UniTask<AudioClip> DownloadAudioClip(string url)
    {
        var www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG); // ext is ".mp3"

        await www.SendWebRequest();

        var audioClip = DownloadHandlerAudioClip.GetContent(www);

        return audioClip;
    }
}
