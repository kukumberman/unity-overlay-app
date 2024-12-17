using System;
using System.Windows.Forms;
using UnityEngine;

public static class DragDropEventHandlerSample
{
    public static void DragEnter(object sender, DragEventArgs e)
    {
        Debug.LogError("DragEnter");

        e.Effect = DragDropEffects.Move;
    }

    public static void DragLeave(object sender, EventArgs e)
    {
        Debug.LogError("DragLeave");
    }

    public static void DragDrop(object sender, DragEventArgs e)
    {
        Debug.LogError("DragDrop");

        var data = e.Data.GetData(DataFormats.FileDrop, false);
        var files = data as string[];

        if (files != null)
        {
            foreach (var item in files)
            {
                Debug.Log(item);
            }
        }

        Debug.Log("GetFormats(false)");
        var formats1 = e.Data.GetFormats(false);
        foreach (var item in formats1)
        {
            Debug.Log(item);
        }

        Debug.Log("GetFormats(true)");
        var formats2 = e.Data.GetFormats(true);
        foreach (var item in formats2)
        {
            Debug.Log(item);
        }
    }

    public static void DragOver(object sender, DragEventArgs e)
    {
        Debug.Log("DragOver");
    }
}
