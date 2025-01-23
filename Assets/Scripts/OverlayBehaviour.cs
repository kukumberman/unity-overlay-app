using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OverlayBehaviour : MonoBehaviour
{
    public event Action<List<string>> OnFilesDropped;

    [SerializeField]
    private Text _txt;

    [SerializeField]
    private Text _txtDropFiles;

    [SerializeField]
    private RectTransform _safeArea;

    [SerializeField]
    private Texture2D _trayIconTexture;

    [SerializeField]
    private bool _autoRaycast;

    [SerializeField]
    private bool _hasInteraction;

    [SerializeField]
    private bool _useExternalFileDrop;

    private IOverlay _overlay;
    private Tray _tray;
    private ExternalDragAndDrop _dragAndDrop;

    private IUnityOverlayRaycaster[] _interactors = Array.Empty<IUnityOverlayRaycaster>();

    public bool AutoRaycastInteraction
    {
        get => _autoRaycast;
        set => _autoRaycast = value;
    }

    public bool HasInteraction
    {
        get => _hasInteraction;
        set => _hasInteraction = value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    public static void RunBeforeSplashScreen()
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

        //Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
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
        _interactors = GetComponents<IUnityOverlayRaycaster>();

        if (!Application.isEditor)
        {
#if UNITY_STANDALONE_WIN
            SetupAsWin32();
#endif
        }
    }

    private void SetupAsWin32()
    {
        var hWnd = User32.FindWindow("UnityWndClass", Application.productName);

        _overlay = new OverlayWin32(hWnd);
        _overlay.IsTopmost = true;
        _overlay.IsTransparent = true;
        _overlay.IsVisibleInTaskbar = false;

        TrayItems.ScreenshotButton.Click += ScreenshotButton_Click;
        TrayItems.ExitButton.Click += ExitButton_Click;
        TrayItems.Checkbox.CheckedChanged += Checkbox_CheckedChanged;

        foreach (var item in TrayItems.Collection)
        {
            item.Click += TrayItems.HandleClick;
        }

        _tray = new Tray(hWnd);
        _tray.InitTray(Application.productName, _trayIconTexture);
        _tray.SetupItems(TrayItems.Collection);

        if (_useExternalFileDrop)
        {
            _dragAndDrop = new ExternalDragAndDrop(hWnd);
            _dragAndDrop.InstallHook();
            _dragAndDrop.DragDrop += DragAndDrop_DragDrop;
        }

        PrintHWND(hWnd);

        //DragDropVersion1.Initialize(hWnd);
    }

    private void ScreenshotButton_Click(object sender, EventArgs e)
    {
        var exclude = TrayItems.CheckboxExcludeFromCapture.Checked;

        CustomScreenCapture.MakeScreenshot(exclude);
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
        OnFilesDropped?.Invoke(files);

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

        if (_autoRaycast)
        {
            _hasInteraction = CheckIfHasInteraction();
        }

        if (_txt != null)
        {
            _txt.text = $"{Time.frameCount} {_hasInteraction}";
        }

        if (_overlay != null)
        {
            _overlay.IsClickthrough = !_hasInteraction;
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

    private bool CheckIfHasInteraction()
    {
        var mousePosition = Input.mousePosition;

        var value = false;

        for (int i = 0; i < _interactors.Length; i++)
        {
            var item = _interactors[i];

            if (!item.IsActive())
            {
                continue;
            }

            if (item.Raycast(mousePosition))
            {
                return true;
            }
        }

        return value;
    }
}
