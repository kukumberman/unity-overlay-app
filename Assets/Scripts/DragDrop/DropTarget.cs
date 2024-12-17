using System;
using System.Windows.Forms;
using IComDataObject = System.Runtime.InteropServices.ComTypes.IDataObject;

public class DropTarget : IOleDropTarget
{
    public event EventHandler<DragEventArgs> DragEnter;
    public event EventHandler<DragEventArgs> DragDrop;
    public event EventHandler DragLeave;
    public event EventHandler<DragEventArgs> DragOver;

    private IDataObject lastDataObject;

    private DragDropEffects lastEffect;

    public readonly IntPtr Handle;

    public DropTarget(IntPtr handle)
    {
        Handle = handle;
    }

    private DragEventArgs CreateDragEventArgs(
        object pDataObj,
        int grfKeyState,
        POINT pt,
        int pdwEffect
    )
    {
        IDataObject data;
        if (pDataObj == null)
        {
            data = this.lastDataObject;
        }
        else if (pDataObj is IDataObject)
        {
            data = (IDataObject)pDataObj;
        }
        else
        {
            if (!(pDataObj is IComDataObject))
            {
                return null;
            }
            data = new DataObject(pDataObj);
        }
        DragEventArgs result = new DragEventArgs(
            data,
            grfKeyState,
            pt.x,
            pt.y,
            (DragDropEffects)pdwEffect,
            this.lastEffect
        );
        this.lastDataObject = data;
        return result;
    }

    int IOleDropTarget.OleDragEnter(object pDataObj, int grfKeyState, POINT pt, ref int pdwEffect)
    {
        DragEventArgs dragEventArgs = this.CreateDragEventArgs(
            pDataObj,
            grfKeyState,
            new POINT { x = pt.x, y = pt.y },
            pdwEffect
        );
        if (dragEventArgs != null)
        {
            DragEnter(this, dragEventArgs);
            pdwEffect = (int)dragEventArgs.Effect;
            this.lastEffect = dragEventArgs.Effect;
        }
        else
        {
            pdwEffect = 0;
        }
        return 0;
    }

    int IOleDropTarget.OleDragOver(int grfKeyState, POINT pt, ref int pdwEffect)
    {
        DragEventArgs dragEventArgs = this.CreateDragEventArgs(
            null,
            grfKeyState,
            new POINT { x = pt.x, y = pt.y },
            pdwEffect
        );
        DragOver(this, dragEventArgs);
        pdwEffect = (int)dragEventArgs.Effect;
        this.lastEffect = dragEventArgs.Effect;
        return 0;
    }

    int IOleDropTarget.OleDragLeave()
    {
        DragLeave(this, EventArgs.Empty);
        return 0;
    }

    int IOleDropTarget.OleDrop(object pDataObj, int grfKeyState, POINT pt, ref int pdwEffect)
    {
        DragEventArgs dragEventArgs = this.CreateDragEventArgs(
            pDataObj,
            grfKeyState,
            new POINT { x = pt.x, y = pt.y },
            pdwEffect
        );
        if (dragEventArgs != null)
        {
            DragDrop(this, dragEventArgs);
            pdwEffect = (int)dragEventArgs.Effect;
        }
        else
        {
            pdwEffect = 0;
        }
        this.lastEffect = DragDropEffects.None;
        this.lastDataObject = null;
        return 0;
    }
}
