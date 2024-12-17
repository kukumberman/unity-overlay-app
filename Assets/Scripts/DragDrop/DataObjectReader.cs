using System;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;
using IComDataObject = System.Runtime.InteropServices.ComTypes.IDataObject;

public class DataObjectReader : MonoBehaviour
{
    public static void DropViaCom(IComDataObject dataObject)
    {
        // example usage here
        // https://stackoverflow.com/questions/449872/how-drag-and-drop-of-files-is-done
        // https://github.com/microsoft/vscode/issues/91132
        // https://github.com/ocornut/imgui/issues/2602
        // https://gist.github.com/alexgwalley/ca421457754e3177a361ecf31c3a2ce8

        // cfFormat types https://learn.microsoft.com/ru-ru/windows/win32/dataxchg/standard-clipboard-formats

        const short CF_HDROP = 15; // (short)(ushort)DataFormats.GetFormat(DataFormats.FileDrop).Id

        FORMATETC formatetc = default(FORMATETC);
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
            Debug.Log("dataObject.QueryGetData");

            dataObject.GetData(ref formatetc, out medium);

            if (medium.unionmember != IntPtr.Zero)
            {
                Debug.Log("dataObject.GetData");
                //result = GetDataFromHGLOBLAL(format, medium.unionmember);
            }
        }
        else
        {
            // https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-erref/705fb797-2175-4a90-b5a3-3918024b10b8
            // OLE_E_ADVISENOTSUPPORTED 0x80040003

            Debug.Log(result.ToString("X2"));
        }
    }
}
