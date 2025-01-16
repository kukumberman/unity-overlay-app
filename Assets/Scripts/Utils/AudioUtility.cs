using System;
using UnityEngine;

public static class AudioUtility
{
    /// <summary>
    /// https://discussions.unity.com/t/how-to-split-up-audioclip-into-chunks-of-10ms/204935/2
    /// </summary>
    /// <param name="originalClip"></param>
    /// <param name="startPosSec"></param>
    /// <param name="lengthSec"></param>
    /// <returns></returns>
    public static AudioClip TrimAudioClip(
        AudioClip originalClip,
        float startPosSec,
        float lengthSec
    )
    {
        int channels = originalClip.channels;
        int frequency = originalClip.frequency;

        // Calculate sample positions
        int startSample = Mathf.FloorToInt(startPosSec * frequency) * channels;
        int lengthSamples = Mathf.FloorToInt(lengthSec * frequency) * channels;

        // Get all samples from the original clip
        float[] originalSamples = new float[originalClip.samples * channels];
        originalClip.GetData(originalSamples, 0);

        // Extract the relevant samples
        float[] trimmedSamples = new float[lengthSamples];
        Array.Copy(originalSamples, startSample, trimmedSamples, 0, lengthSamples);

        // Create the new AudioClip
        AudioClip trimmedClip = AudioClip.Create(
            originalClip.name + "_Trimmed",
            lengthSamples / channels,
            channels,
            frequency,
            false
        );
        trimmedClip.SetData(trimmedSamples, 0);

        return trimmedClip;
    }
}
