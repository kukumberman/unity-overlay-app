using System.IO;
using UnityEngine;

public class SteganographySample : MonoBehaviour
{
    [SerializeField]
    private Texture2D _textureToEncode;

    [SerializeField]
    private string _message;

    private void Start()
    {
        var format = Steganography.Format.RGBA2;

        var maxSize = Steganography.TextureMaxDataSize(_textureToEncode, format);
        Debug.Log(maxSize);

        var encodedTexture = Steganography.Encode(_textureToEncode, _message, format);

        var text = Steganography.DecodeAsString(encodedTexture);

        Debug.Log(text);
        Debug.Log(text == _message);

        var bytes = encodedTexture.EncodeToPNG();
        var path = Path.Join(Application.persistentDataPath, _textureToEncode.name + ".png");

        File.WriteAllBytes(path, bytes);

        Destroy(encodedTexture);

        LoadTexture(path);
    }

    private void LoadTexture(string path)
    {
        var bytes = File.ReadAllBytes(path);

        var newTexture = new Texture2D(1, 1);
        newTexture.LoadImage(bytes, false);

        var text = Steganography.DecodeAsString(newTexture);

        Debug.Log(text);
        Debug.Log(text == _message);

        Destroy(newTexture);
    }

    [ContextMenu(nameof(LogFile))]
    private void LogFile()
    {
        var path = Path.Combine(Application.persistentDataPath, "banana_1f34c - Copy.png");

        Debug.Log(File.GetCreationTime(path));
        Debug.Log(File.GetLastWriteTime(path));
        Debug.Log(File.GetLastAccessTime(path));
    }
}
