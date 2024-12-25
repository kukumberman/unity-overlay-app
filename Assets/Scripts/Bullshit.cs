using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Pool;

public class Bullshit : MonoBehaviour
{
#if UNITY_EDITOR
    private static readonly Type s_GameViewType = typeof(EditorWindow).Assembly.GetType(
        "UnityEditor.GameView"
    );

    private static readonly BindingFlags s_Flags =
        BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetProperty;

    private static readonly PropertyInfo s_Get_TargetInParent = s_GameViewType.GetProperty(
        "targetInParent",
        s_Flags
    );

    private static EditorWindow s_GameView;
#endif

    [SerializeField]
    private WindowColliderComponent _prefab;

    [SerializeField]
    private bool _convertScreenToClient;

    [Header("Materials")]
    [SerializeField]
    private Material _materialEditor;

    [SerializeField]
    private Material _materialDebug;

    [SerializeField]
    private Material _materialRuntime;

    [Header("Debug")]
    [SerializeField]
    private RectTransform _debugOriginTopLeft;

    private INativeWindowManager _windowManager;
    private Rect _gameViewRect;
    private IReadOnlyList<WindowDescription> _windows;
    private ObjectPool<WindowColliderComponent> _objectPool;

    private List<WindowColliderComponent> _activeColliders = new();

    private Camera _camera;
    private Material _material;

    private void Start()
    {
#if UNITY_EDITOR
        var array = Resources.FindObjectsOfTypeAll(s_GameViewType);

        s_GameView = array.Length > 0 ? (EditorWindow)array[0] : null;
#endif
        _prefab.gameObject.SetActive(false);
        _prefab.DisplayText = Debug.isDebugBuild;

        if (_debugOriginTopLeft.gameObject != null)
        {
            _debugOriginTopLeft.gameObject.SetActive(false);
        }

        _material = GetMaterial();

        _objectPool = new ObjectPool<WindowColliderComponent>(
            CreateFunc,
            ActionOnGet,
            ActionOnRelease
        );

        _camera = Camera.main;

#if UNITY_STANDALONE_WIN
        _windowManager = new NativeWindowManagerWin32();
#else
        _windowManager = new NativeWindowManagerUnsupportedPlatform();
#endif
    }

    private void Update()
    {
        for (int i = 0; i < _activeColliders.Count; i++)
        {
            _objectPool.Release(_activeColliders[i]);
        }

        _activeColliders.Clear();

        _gameViewRect = GetWindowRect();

        _windows = _windowManager.GetWindows();

#if UNITY_EDITOR
        if (_debugOriginTopLeft != null)
        {
            _debugOriginTopLeft.gameObject.SetActive(_windows.Count > 0);
        }
#endif

        foreach (var window in _windows)
        {
            HandleWindowUpdate(window);
        }
    }

    private void HandleWindowUpdate(WindowDescription window)
    {
        var collider = _objectPool.Get();
        _activeColliders.Add(collider);

        collider.UpdateDebugText(window);

        var rect = _convertScreenToClient ? ScreenToClient(window.Rect) : window.Rect;

        var screenTopLeft = rect.min;
        var screenBottomRight = rect.max;

        screenTopLeft.y = Screen.height - screenTopLeft.y;
        screenBottomRight.y = Screen.height - screenBottomRight.y;

#if UNITY_EDITOR
        if (_debugOriginTopLeft != null)
        {
            var sizeDelta = Vector2.zero;
            sizeDelta.x = screenBottomRight.x - screenTopLeft.x;
            sizeDelta.y = screenTopLeft.y - screenBottomRight.y;

            var canvas = _debugOriginTopLeft.GetComponentInParent<Canvas>();
            sizeDelta *= 1f / canvas.scaleFactor;

            _debugOriginTopLeft.gameObject.SetActive(true);
            _debugOriginTopLeft.position = screenTopLeft;
            _debugOriginTopLeft.sizeDelta = sizeDelta;
        }
#endif
        var worldTopLeft = _camera.ScreenToWorldPoint(screenTopLeft);
        var worldBottomRight = _camera.ScreenToWorldPoint(screenBottomRight);

        var min = worldTopLeft;
        min.y = worldBottomRight.y;

        var max = worldBottomRight;
        max.y = worldTopLeft.y;

        var bounds = new Bounds();
        bounds.SetMinMax(min, max);

        var position = bounds.center;
        position.z = 0;

        var scale = bounds.size;

        collider.SetWorldPositionAndScale(position, scale);
    }

    private Rect ScreenToClient(Rect rect)
    {
        rect.x -= _gameViewRect.x;
        rect.y -= _gameViewRect.y;

        var min = ScreenToClient(rect.min);
        var max = ScreenToClient(rect.max);

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private Vector2 ScreenToClient(Vector2 point)
    {
        var result = Vector2.zero;

        var x01 = Mathf.InverseLerp(0, _gameViewRect.width, point.x);
        var y01 = Mathf.InverseLerp(0, _gameViewRect.height, point.y);

        result.x = Mathf.Lerp(0, Screen.width, x01);
        result.y = Mathf.Lerp(0, Screen.height, y01);

        return result;
    }

    private WindowColliderComponent CreateFunc()
    {
        var instance = Instantiate(_prefab);
        instance.SetMaterial(_material);
        return instance;
    }

    private Material GetMaterial()
    {
        if (Application.isEditor)
        {
            return _materialEditor;
        }

        if (Debug.isDebugBuild)
        {
            return _materialDebug;
        }

        return _materialRuntime;
    }

    private void ActionOnGet(WindowColliderComponent instance)
    {
        instance.gameObject.SetActive(true);
    }

    private void ActionOnRelease(WindowColliderComponent instance)
    {
        instance.gameObject.SetActive(false);
    }

    private static Rect GetWindowRect()
    {
#if UNITY_EDITOR
        if (s_GameView == null)
        {
            return new Rect(0, 0, 0, 0);
        }
        var rect = s_GameView.position;

        var targetInParent = (Rect)s_Get_TargetInParent.GetValue(s_GameView);
        var absoluteRect = new Rect(rect.position + targetInParent.position, targetInParent.size);

        return absoluteRect;
#else
        var position = Screen.mainWindowPosition;
        return new Rect(position, new Vector2(Screen.width, Screen.height));
#endif
    }
}
