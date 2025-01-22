using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.LookAt;
using Live2D.Cubism.Framework.MouthMovement;
using Live2D.Cubism.Framework.Raycasting;
using UnityEngine;

public class InteractiveCharacterBehaviour : MonoBehaviour
{
    [SerializeField]
    private OverlayBehaviour _overlayBehaviour;

    [SerializeField]
    private CubismModel _prefab;

    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    private float _minScale;

    [SerializeField]
    private float _maxScale;

    [SerializeField]
    private float _scrollScale;

    [SerializeField]
    private ParticleSystem _particleSystem;

    [SerializeField]
    private bool _lookAtMouse;

    [SerializeField]
    private bool _logEvents;

    private Transform _origin;

    private CubismModel _model;
    private CubismRaycaster _raycaster;
    private CubismRaycastHit[] _hitResults;
    private CubismLookTargetBehaviour _lookTarget;

    private Camera _camera;

    private bool _raycast = false;
    private bool _previousRaycast = false;

    private bool _isDragging = false;

    private Vector3 _mousePosition;
    private Vector3 _dragOffset;

    private float _currentScale;

    private readonly KeyCode _mouseKey = KeyCode.Mouse0;

    private void Start()
    {
        _origin = transform;

        _camera = Camera.main;
        _hitResults = new CubismRaycastHit[4];

        _model = Instantiate(_prefab, _origin);
        _raycaster = _model.GetComponent<CubismRaycaster>();

        if (_model.TryGetComponent<CubismLookController>(out var lookController))
        {
            var target = lookController.Target as GameObject;
            _lookTarget = target.GetComponent<CubismLookTargetBehaviour>();
        }

        var mouthInput = _model.GetComponent<CubismAudioMouthInput>();
        if (mouthInput != null)
        {
            mouthInput.AudioInput = _audioSource;
        }

        _currentScale = _origin.localScale.x;
        _origin.localScale = GetScale();

        _particleSystem.Stop();
    }

    private void Update()
    {
        _mousePosition = Input.mousePosition;

        if (!_isDragging)
        {
            DoRaycast();
        }

        if (Input.GetKeyDown(_mouseKey) && _raycast && !_isDragging)
        {
            BeginDrag();
        }

        if (Input.GetKeyUp(_mouseKey) && _isDragging)
        {
            EndDrag();
        }

        if (_isDragging)
        {
            DoDrag();

            HandleScroll();
        }

        var mouseWorldPosition = MouseWorldPosition();

        if (_raycast)
        {
            _particleSystem.transform.position = mouseWorldPosition;
        }

        if (_lookAtMouse && _lookTarget != null)
        {
            _lookTarget.transform.position = mouseWorldPosition;
        }
    }

    private void DoRaycast()
    {
        if (_raycaster == null)
        {
            return;
        }

        var ray = _camera.ScreenPointToRay(_mousePosition);
        var hitCount = _raycaster.Raycast(ray, _hitResults);

        _raycast = hitCount > 0;

        if (_raycast != _previousRaycast)
        {
            _previousRaycast = _raycast;

            OnSelectionChanged();

            if (_raycast)
            {
                OnSelect();
            }
            else
            {
                OnDeselect();
            }
        }
    }

    private void OnSelectionChanged()
    {
        if (_raycast)
        {
            _particleSystem.Play();
        }
        else
        {
            _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void OnSelect()
    {
        LogEvent("OnSelect");

        _overlayBehaviour.AutoRaycastInteraction = false;
        _overlayBehaviour.HasInteraction = true;
    }

    private void OnDeselect()
    {
        LogEvent("OnDeselect");

        _overlayBehaviour.AutoRaycastInteraction = true;
        _overlayBehaviour.HasInteraction = false;
    }

    private void BeginDrag()
    {
        LogEvent("BeginDrag");

        _isDragging = true;

        var mouseWorldPosition = MouseWorldPosition();
        _dragOffset = mouseWorldPosition - _origin.position;
    }

    private void EndDrag()
    {
        LogEvent("EndDrag");

        _isDragging = false;
    }

    private void DoDrag()
    {
        var mouseWorldPosition = MouseWorldPosition();
        mouseWorldPosition -= _dragOffset;

        mouseWorldPosition.z = 0;

        _origin.position = mouseWorldPosition;
    }

    private Vector3 MouseWorldPosition()
    {
        var pos = _camera.ScreenToWorldPoint(_mousePosition);
        pos.z = 0;
        return pos;
    }

    private Vector3 GetScale()
    {
        return new Vector3(_currentScale, _currentScale, 1);
    }

    private void HandleScroll()
    {
        var scroll = Input.mouseScrollDelta.y;
        var scrollSign = Math.Sign(scroll);

        if (scrollSign != 0)
        {
            var newValue = _currentScale + scrollSign * _scrollScale;
            _currentScale = Math.Clamp(newValue, _minScale, _maxScale);
            var scale = GetScale();

            var mouseWorldPosition = MouseWorldPosition();
            ScaleAround(_origin.gameObject, mouseWorldPosition, scale);
            _dragOffset = mouseWorldPosition - _origin.position;
        }
    }

    private void LogEvent(string message)
    {
        if (_logEvents)
        {
            Debug.Log(message);
        }
    }

    /// <summary>
    /// https://discussions.unity.com/t/scaling-an-object-from-a-different-center/2508/5
    /// </summary>
    /// <param name="target"></param>
    /// <param name="pivot"></param>
    /// <param name="newScale"></param>
    public void ScaleAround(GameObject target, Vector3 pivot, Vector3 newScale)
    {
        Vector3 A = target.transform.localPosition;
        Vector3 B = pivot;

        Vector3 C = A - B; // diff from object pivot to desired pivot/origin

        float RS = newScale.x / target.transform.localScale.x; // relataive scale factor

        // calc final position post-scale
        Vector3 FP = B + C * RS;

        // finally, actually perform the scale/translation
        target.transform.localScale = newScale;
        target.transform.localPosition = FP;
    }
}
