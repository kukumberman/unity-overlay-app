using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using IComDataObject = System.Runtime.InteropServices.ComTypes.IDataObject;

public static class Ole32
{
    public const string DLL_NAME = "ole32.dll";

    [DllImport(DLL_NAME)]
    public static extern uint RegisterDragDrop(
        IntPtr hwnd,
        [MarshalAs(UnmanagedType.Interface)] IOleDropTarget dropTarget
    );

    [DllImport(DLL_NAME)]
    public static extern uint RevokeDragDrop(IntPtr hwnd);

    [DllImport(DLL_NAME)]
    public static extern uint OleInitialize(IntPtr pvReserved);
}

// https://github.com/timheuer/CodePreviewHandler/blob/master/HtmlViewer/Interop.cs

[ComVisible(true)]
[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("00000122-0000-0000-C000-000000000046")]
public interface IOleDropTarget
{
    [PreserveSig]
    int DragEnter(
        [In] IComDataObject dataObject,
        [In] uint keyState,
        [In] POINT point,
        [In, Out] ref DROPEFFECT effect
    );

    [PreserveSig]
    int DragOver([In] uint keyState, [In] POINT point, [In, Out] ref DROPEFFECT effect);

    [PreserveSig]
    int DragLeave();

    [PreserveSig]
    int Drop(
        [In] IComDataObject dataObject,
        [In] uint keyState,
        [In] POINT point,
        [In, Out] ref DROPEFFECT effect
    );
}

// IDropSource

public class OleDropTarget : IOleDropTarget
{
    public event EventHandler<MyDragEventArgs> DragEnter;
    public event EventHandler<MyDragEventArgs> DragDrop;
    public event EventHandler DragLeave;
    public event EventHandler<MyDragEventArgs> DragOver;

    private IComDataObject _lastDataObject;
    private DROPEFFECT _lastEffect;

    int IOleDropTarget.DragEnter(
        IComDataObject dataObject,
        uint keyState,
        POINT point,
        ref DROPEFFECT effect
    )
    {
        var drgevent = CreateDragEventArgs(dataObject, keyState, point, effect);
        DragEnter?.Invoke(this, drgevent);
        _lastEffect = effect = drgevent.Effect;
        return 0;
    }

    int IOleDropTarget.DragLeave()
    {
        DragLeave?.Invoke(this, EventArgs.Empty);
        _lastDataObject = null;
        return 0;
    }

    int IOleDropTarget.DragOver(uint keyState, POINT point, ref DROPEFFECT effect)
    {
        var drgevent = CreateDragEventArgs(null, keyState, point, effect);
        DragOver?.Invoke(this, drgevent);
        _lastEffect = effect = drgevent.Effect;
        return 0;
    }

    int IOleDropTarget.Drop(
        IComDataObject dataObject,
        uint keyState,
        POINT point,
        ref DROPEFFECT effect
    )
    {
        var drgevent = CreateDragEventArgs(dataObject, keyState, point, effect);
        DragDrop?.Invoke(this, drgevent);
        effect = drgevent.Effect;

        // temp
        DropFilesSample.DropViaCom(dataObject);

        return 0;
    }

    private MyDragEventArgs CreateDragEventArgs(
        IComDataObject dataObject,
        uint grfKeyState,
        POINT pt,
        DROPEFFECT pdwEffect
    )
    {
        // https://github.com/dotnet/winforms/blob/a5281d9a6011c880b612076399251565897b95ad/src/System.Windows.Forms/src/System/Windows/Forms/OLE/DropTarget.cs#L95
        // https://github.com/dahall/Vanara/blob/b2a213a74767701e03361aafb64b960196cad1bb/Windows.Shell.Common/ShellExtensions/ShellDropTarget.cs#L24

        var data = dataObject ?? _lastDataObject;

        MyDragEventArgs dragEvent = new MyDragEventArgs(
            data,
            (int)grfKeyState,
            pt.x,
            pt.y,
            pdwEffect,
            _lastEffect
        );

        _lastDataObject = data;

        return dragEvent;
    }
}

[Flags]
public enum DROPEFFECT : uint
{
    /// <summary>Drop target cannot accept the data.</summary>
    DROPEFFECT_NONE = 0,

    /// <summary>Drop results in a copy. The original data is untouched by the drag source.</summary>
    DROPEFFECT_COPY = 1,

    /// <summary>Drag source should remove the data.</summary>
    DROPEFFECT_MOVE = 2,

    /// <summary>Drag source should create a link to the original data.</summary>
    DROPEFFECT_LINK = 4,

    /// <summary>
    /// Scrolling is about to start or is currently occurring in the target. This value is used in addition to the other values.
    /// </summary>
    DROPEFFECT_SCROLL = 0x80000000,
}

public class MyDragEventArgs : EventArgs
{
    public MyDragEventArgs(
        IComDataObject data,
        int keyState,
        int x,
        int y,
        DROPEFFECT allowedEffect,
        DROPEFFECT lastEffect
    )
    {
        Data = data;
        KeyState = keyState;
        X = x;
        Y = y;
        AllowedEffect = allowedEffect;
        Effect = lastEffect;
    }

    /// <summary>Gets which drag-and-drop operations are allowed by the originator (or source) of the drag event.</summary>
    public DROPEFFECT AllowedEffect { get; }

    /// <summary>Gets the IDataObject that contains the data associated with this event.</summary>
    public IComDataObject Data { get; }

    /// <summary>Gets or sets the target drop effect in a drag-and-drop operation.</summary>
    public DROPEFFECT Effect { get; set; }

    /// <summary>Gets the current state of the SHIFT, CTRL, and ALT keys, as well as the state of the mouse buttons.</summary>
    public int KeyState { get; }

    /// <summary>Gets the x-coordinate of the mouse pointer, in screen coordinates.</summary>
    public int X { get; }

    /// <summary>Gets the y-coordinate of the mouse pointer, in screen coordinates.</summary>
    public int Y { get; }
}

public static class DropFilesSample
{
    private static void Log(string msg)
    {
        UnityEngine.Debug.Log(msg);
    }

    private static void Log(object msg)
    {
        UnityEngine.Debug.Log(msg);
    }

    public static void DropViaCom(IComDataObject dataObject)
    {
        Log("PrintFilesCom");

        // example usage here
        // https://stackoverflow.com/questions/449872/how-drag-and-drop-of-files-is-done
        // https://github.com/microsoft/vscode/issues/91132
        // https://github.com/ocornut/imgui/issues/2602
        // https://gist.github.com/alexgwalley/ca421457754e3177a361ecf31c3a2ce8

        // cfFormat types https://learn.microsoft.com/ru-ru/windows/win32/dataxchg/standard-clipboard-formats

        const short CF_HDROP = 15;

        FORMATETC formatetc = default(FORMATETC);
        formatetc.cfFormat = (short)(ushort)DataFormats.GetFormat(DataFormats.FileDrop).Id;
        formatetc.cfFormat = CF_HDROP;
        formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
        formatetc.lindex = -1;
        formatetc.tymed = TYMED.TYMED_HGLOBAL;
        formatetc.ptd = IntPtr.Zero;

        STGMEDIUM medium = default(STGMEDIUM);
        medium.tymed = TYMED.TYMED_HGLOBAL;

        var result = dataObject.QueryGetData(ref formatetc);

        if (result == 0)
        {
            Log("QueryGetData OK");

            dataObject.GetData(ref formatetc, out medium);

            if (medium.unionmember != IntPtr.Zero)
            {
                Log("dataObject.GetData OK");
                //result = GetDataFromHGLOBLAL(format, medium.unionmember);
            }
        }
        else
        {
            // https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-erref/705fb797-2175-4a90-b5a3-3918024b10b8
            // OLE_E_ADVISENOTSUPPORTED 0x80040003

            Log(result.ToString("X2"));
        }
    }

    public static void DropViaWF(IComDataObject dataObject)
    {
        Log("PrintFiles");

        var data = new System.Windows.Forms.DataObject(dataObject);

        //var fileData = data.GetData(DataFormats.FileDrop);
        //var arr = fileData as string[];

        var arr = data.GetFileDropList();

        //Log(fileData != null);
        Log(arr != null);

        if (arr != null)
        {
            foreach (var item in arr)
            {
                Log(item);
            }
        }
    }
}
