using System;
using System.Reflection;
using System.Windows.Forms;
using UnityEngine;

public static class DragDropVersion2
{
    public static void Initialize(IntPtr hWnd)
    {
        var control = new Form();

        var window = typeof(Control)
            .GetField("window", BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(control);

        var handleField = typeof(NativeWindow).GetField(
            "handle",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        handleField.SetValue(window, hWnd);

        control.AllowDrop = true;
        control.DragEnter += DragDropEventHandlerSample.DragEnter;
        control.DragLeave += DragDropEventHandlerSample.DragLeave;
        control.DragDrop += DragDropEventHandlerSample.DragDrop;
        control.DragOver += DragDropEventHandlerSample.DragOver;

        Debug.Log(control.IsHandleCreated);
        Debug.Log("TrickyWinForms");
    }
}
