using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OverlayBehaviour : MonoBehaviour
{
    [SerializeField]
    private Text _txt;

    [SerializeField]
    private Text _txtDropFiles;

    [SerializeField]
    private RectTransform _safeArea;

    [SerializeField]
    private Texture2D _trayIconTexture;

    private Overlay _overlay;
    private Tray _tray;
    private ExternalDragAndDrop _dragAndDrop;

    private PointerEventData _pointerEventData = null;
    private readonly List<RaycastResult> _resultAppendList = new();

    OleDropTarget _dropTarget = null;

    private IntPtr hWnd = IntPtr.Zero;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    public static void Foo()
    {
        Debug.Log("BeforeSplashScreen");

        Application.runInBackground = true;

        var display = Screen.mainWindowDisplayInfo;
        //Debug.Log(display.name);
        //Debug.Log(display.width);
        //Debug.Log(display.height);
        //Debug.Log(display.refreshRate);
        //Debug.Log(display.workArea);

        Screen.SetResolution(display.width, display.height, true);
    }

    private void OnEnable()
    {
        ScreenUtility.OnScreenResolutionChanged += ScreenUtility_OnScreenResolutionChanged;
    }

    private void OnDisable()
    {
        ScreenUtility.OnScreenResolutionChanged -= ScreenUtility_OnScreenResolutionChanged;
    }

    private void Start()
    {
        if (!Application.isEditor)
        {
            Change();
        }

        _pointerEventData = new PointerEventData(null);
    }

    private void OnDestroy()
    {
        if (hWnd != IntPtr.Zero)
        {
            var result = Ole32.RevokeDragDrop(hWnd);
            Debug.Log(result.ToString("X"));
        }
    }

    private void Change()
    {
        var hWnd = User32.GetActiveWindow();

        var margins = new MARGINS { cxLeftWidth = -1 };
        Dwmapi.DwmExtendFrameIntoClientArea(hWnd, ref margins);

        var exStyle = User32.GetWindowLong(hWnd, User32.GWL_EXSTYLE);
        exStyle |= User32.WS_EX_LAYERED;
        exStyle |= User32.WS_EX_TRANSPARENT;

        User32.SetWindowLong(hWnd, User32.GWL_EXSTYLE, exStyle);

        User32.SetWindowPos(hWnd, new IntPtr(User32.HWND_TOPMOST), 0, 0, 0, 0, 0);

        _overlay = new Overlay(hWnd);

        _overlay.VisibleInTaskbar(false);

        _tray = new Tray(hWnd);
        _tray.InitTray(
            Application.productName,
            _trayIconTexture,
            new Tray.MenuItem[]
            {
                new()
                {
                    buttonText = "Exit",
                    callback = (object sender, EventArgs e) =>
                    {
                        Shutdown();
                    }
                },
                new Tray.MenuItem() { separator = true },
                new Tray.MenuItem("Exit 2", Shutdown),
            }
        );

        _dragAndDrop = new ExternalDragAndDrop(hWnd);
        _dragAndDrop.InstallHook();
        _dragAndDrop.DragDrop += DragAndDrop_DragDrop;

        RegisterOleFileDrop();
    }

    private void RegisterOleFileDrop()
    {
        hWnd = User32.GetActiveWindow();

        _dropTarget = new OleDropTarget();
        _dropTarget.DragEnter += DragEnter;
        _dropTarget.DragLeave += DragLeave;
        _dropTarget.DragDrop += DragDrop;
        _dropTarget.DragOver += DragOver;

        // https://learn.microsoft.com/ru-ru/windows/win32/com/com-error-codes-1
        const uint DRAGDROP_E_INVALIDHWND = 0x80040102;

        Debug.Log("OleInitialize");
        var result = Ole32.OleInitialize(IntPtr.Zero);
        Debug.Log(result.ToString("X"));
        // S_FALSE 0x00000001

        Debug.Log("RegisterDragDrop");
        result = Ole32.RegisterDragDrop(hWnd, _dropTarget);
        Debug.Log(result.ToString("X"));
        // S_OK 0x00000000

        if (result == DRAGDROP_E_INVALIDHWND)
        {
            Debug.Log("DRAGDROP_E_INVALIDHWND");
        }
    }

    private void DragEnter(object sender, MyDragEventArgs e)
    {
        Debug.LogError("DragEnter");

        e.Effect = DROPEFFECT.DROPEFFECT_MOVE;
    }

    private void DragLeave(object sender, EventArgs e)
    {
        Debug.LogError("DragLeave");
    }

    private void DragDrop(object sender, MyDragEventArgs e)
    {
        Debug.LogError("DragDrop");

        Debug.Log(e.Data.GetType()); // System.__ComObject
    }

    private void DragOver(object sender, MyDragEventArgs e)
    {
        //Debug.Log("DragOver");
    }

    private void DragAndDrop_DragDrop(List<string> files, POINT point)
    {
        var sb = new System.Text.StringBuilder();

        var fmt = "{0}: {1}";

        for (int i = 0; i < files.Count; i++)
        {
            string item = files[i];
            sb.AppendLine(string.Format(fmt, i + 1, item));
        }

        var text = sb.ToString();

        if (_txtDropFiles != null)
        {
            var container = _txtDropFiles.rectTransform;

            TextGenerator textGen = new TextGenerator();
            TextGenerationSettings generationSettings = _txtDropFiles.GetGenerationSettings(
                container.rect.size
            );

            float width = textGen.GetPreferredWidth(text, generationSettings);
            float height = textGen.GetPreferredHeight(text, generationSettings);

            container.sizeDelta = new Vector2(width, height);

            _txtDropFiles.text = text;
        }

        Debug.Log(text);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Shutdown();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_tray != null)
            {
                _tray.TriggerBalloonTip("KeyDown", "Space was Pressed!");
            }
        }

        // Dima: always returns false if app is not focused
        // because of UnityEngine.EventSystems.StandaloneInputModule.ShouldIgnoreEventsOnNoFocus

        var hasInteraction = EventSystem.current.IsPointerOverGameObject();

        if (_pointerEventData != null)
        {
            _pointerEventData.position = Input.mousePosition;

            _resultAppendList.Clear();

            EventSystem.current.RaycastAll(_pointerEventData, _resultAppendList);

            hasInteraction = _resultAppendList.Count > 0;
        }

        if (_txt != null)
        {
            _txt.text = $"{Time.frameCount} {hasInteraction}";
        }

        if (_overlay != null)
        {
            _overlay.SetClickthrough(!hasInteraction);
        }

        ScreenUtility.ProcessUpdate();
    }

    private void OnApplicationQuit()
    {
        if (_tray != null)
        {
            _tray.Dispose();
        }

        if (_dragAndDrop != null)
        {
            _dragAndDrop.UninstallHook();
            _dragAndDrop.DragDrop -= DragAndDrop_DragDrop;
        }
    }

    private void Shutdown()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    private void ScreenUtility_OnScreenResolutionChanged()
    {
        AdjustWorkingArea();
    }

    private void AdjustWorkingArea()
    {
        if (_safeArea != null)
        {
            ScreenUtility.AdjustWorkingArea(_safeArea);
        }
    }
}
