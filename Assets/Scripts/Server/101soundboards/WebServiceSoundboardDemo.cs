using System.IO;
using UnityEngine;

public class WebServiceSoundboardDemo : MonoBehaviour
{
    // https://www.101soundboards.com/tts/720680
    private const string NEUROSAMA_BOARD_ID = "720680";

    [SerializeField]
    private string _demoText;

    private readonly Downloader101soundboards _service = new(NEUROSAMA_BOARD_ID);

    [ContextMenu(nameof(PlayDemo))]
    private async void PlayDemo()
    {
        var clip = await _service.TextToSpeech(_demoText);

        Debug.LogFormat("TextToSpeech success: {0}", clip != null);

        if (clip != null)
        {
            Debug.LogFormat("Audio downloaded in {0} ms", _service.Elapsed);

            var path = Path.Combine(
                Application.persistentDataPath,
                string.Format("{0}.wav", clip.name)
            );

            SavWav.Save(path, clip);
        }
    }
}
