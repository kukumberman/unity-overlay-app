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

        Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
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

    private void Change()
    {
        hWnd = User32.GetActiveWindow();

        var margins = new MARGINS { cxLeftWidth = -1 };
        //Dwmapi.DwmExtendFrameIntoClientArea(hWnd, ref margins);

        var exStyle = User32.GetWindowLong(hWnd, User32.GWL_EXSTYLE);
        exStyle |= User32.WS_EX_LAYERED;
        exStyle |= User32.WS_EX_TRANSPARENT;

        //User32.SetWindowLong(hWnd, User32.GWL_EXSTYLE, exStyle);

        //User32.SetWindowPos(hWnd, new IntPtr(User32.HWND_TOPMOST), 0, 0, 0, 0, 0);

        _overlay = new Overlay(hWnd);

        //_overlay.VisibleInTaskbar(false);

        TrayItems.ExitButton.Click += ExitButton_Click;
        TrayItems.Checkbox.CheckedChanged += Checkbox_CheckedChanged;

        _tray = new Tray(hWnd);
        _tray.InitTray(Application.productName, _trayIconTexture);
        _tray.SetupItems(TrayItems.Collection);

        //_dragAndDrop = new ExternalDragAndDrop(hWnd);
        //_dragAndDrop.InstallHook();
        //_dragAndDrop.DragDrop += DragAndDrop_DragDrop;

        PrintHWND(hWnd);

        DragDropVersion1.Initialize(hWnd);
    }

    private void Checkbox_CheckedChanged(object sender, EventArgs e)
    {
        var target = sender as System.Windows.Forms.ToolStripMenuItem;
        Debug.Log(target.Checked);
    }

    private void ExitButton_Click(object sender, EventArgs e)
    {
        Shutdown();
    }

    private static void PrintHWND(IntPtr hwnd)
    {
        Debug.LogFormat("HWND: {0}", hwnd);
        Debug.LogFormat("WindowText: {0}", User32.GetWindowText(hwnd));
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
