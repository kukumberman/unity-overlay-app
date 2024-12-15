using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class SteganographySample : MonoBehaviour
{
    private const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";

    private static readonly Steganography.Format SteganographyFormat = Steganography.Format.RGBA2;

    [SerializeField]
    private Texture2D _textureToEncode;

    [SerializeField]
    private string _message;

    [SerializeField]
    private string _texturePathEditorOnly;

    private void Sample()
    {
        var maxSize = Steganography.TextureMaxDataSize(_textureToEncode, SteganographyFormat);
        Debug.Log(maxSize);

        var encodedTexture = Steganography.Encode(_textureToEncode, _message, SteganographyFormat);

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

    [ContextMenu(nameof(CreateTextures))]
    private void CreateTextures()
    {
        var directory = Application.persistentDataPath;

        for (int i = 0; i < 3; i++)
        {
            CreateTexture(_textureToEncode, directory);
        }
    }

    [ContextMenu(nameof(EditorOnlyDebugTexture))]
    private void EditorOnlyDebugTexture()
    {
        var result = DecodeTexture(_texturePathEditorOnly);

        Debug.Log(result);
    }

    private static void CreateTexture(Texture2D src, string baseDirectory)
    {
        var now = DateTime.Now;

        var dateString = now.ToString(DateTimeFormat);

        var input = string.Join(".", src.name, dateString);
        var inputHashed = HashSHA256(input);

        var message = string.Join(".", input, inputHashed);

        Debug.Log(message);

        var encodedTexture = Steganography.Encode(src, message, SteganographyFormat);

        var bytes = encodedTexture.EncodeToPNG();

        var id = Guid.NewGuid().ToString();
        var fileName = string.Format("{0}.png", id);
        var path = Path.Combine(baseDirectory, fileName);

        File.WriteAllBytes(path, bytes);
        File.SetCreationTime(path, now);
        File.SetLastWriteTime(path, now);
    }

    public static TextureDecodeResult DecodeTexture(string path)
    {
        if (!File.Exists(path))
        {
            return TextureDecodeResult.FileNotFound;
        }

        var dtCreation = File.GetCreationTime(path).ToString(DateTimeFormat);
        var dtLastWrite = File.GetLastWriteTime(path).ToString(DateTimeFormat);

        var bytes = File.ReadAllBytes(path);

        var texture = new Texture2D(1, 1);
        if (!texture.LoadImage(bytes, false))
        {
            return TextureDecodeResult.InvalidBytes;
        }

        var message = Steganography.DecodeAsString(texture);

        var idx = message.LastIndexOf(".");
        var input = message.Substring(0, idx);
        var inputHashed = message.Substring(idx + 1);

        var targetHash = HashSHA256(input);
        var hashMalformed = inputHashed != targetHash;

        if (hashMalformed)
        {
            return TextureDecodeResult.HashMalformed;
        }

        idx = input.IndexOf(".");
        var name = input.Substring(0, idx);
        var dateString = input.Substring(idx + 1);

        if (dateString != dtCreation || dateString != dtLastWrite)
        {
            return TextureDecodeResult.DateMalformed;
        }

        return TextureDecodeResult.Ok;
    }

    public static TextureDecodeResult DecodeTextureSafe(string path)
    {
        try
        {
            return DecodeTexture(path);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            return TextureDecodeResult.Exception;
        }
    }

    private static string HashSHA256(string input)
    {
        var algorithm = SHA256.Create();
        var hashBytes = algorithm.ComputeHash(Encoding.UTF8.GetBytes(input));
        var str = ByteArrayToHexString(hashBytes);
        return str;
    }

    private static string ByteArrayToHexString(byte[] bytes)
    {
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var item in bytes)
        {
            sb.Append(item.ToString("x2"));
        }
        return sb.ToString();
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

public enum TextureDecodeResult
{
    FileNotFound,
    InvalidBytes,
    HashMalformed,
    DateMalformed,
    Ok,
    Exception,
}
