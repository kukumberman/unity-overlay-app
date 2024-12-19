using UnityEngine;

// https://www.youtube.com/watch?v=ICtwTFkvFHY&ab_channel=CodeSavant

public static class MathUtility
{
    public static bool RectsOverlap(Rect a, Rect b, out Rect overlap)
    {
        // Calculate the left, right, top, and bottom of the overlapping area
        float overlapXMin = Mathf.Max(a.xMin, b.xMin);
        float overlapXMax = Mathf.Min(a.xMax, b.xMax);
        float overlapYMin = Mathf.Max(a.yMin, b.yMin);
        float overlapYMax = Mathf.Min(a.yMax, b.yMax);

        // Check if the rectangles overlap (i.e., if the width and height are positive)
        if (overlapXMax > overlapXMin && overlapYMax > overlapYMin)
        {
            // Set the overlap rectangle
            overlap = new Rect(
                overlapXMin,
                overlapYMin,
                overlapXMax - overlapXMin,
                overlapYMax - overlapYMin
            );
            return true; // There is an overlap
        }

        // If there is no overlap, return a zero-sized rectangle
        overlap = new Rect(0, 0, 0, 0);
        return false; // No overlap
    }
}
