using System.Linq;
using UnityEngine;

public class ScreenAreaColliderComponent : MonoBehaviour
{
    [SerializeField]
    private MeshCollider _meshColliderScreenArea;

    [SerializeField]
    private Transform _positionOrigin;

    [SerializeField]
    private Transform _scaleOrigin;

    [SerializeField]
    private bool _useSafeArea;

    [SerializeField]
    private Transform _bottomArea;

    private Camera _camera;

    private Mesh _newMesh;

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
        _camera = Camera.main;

        CreateMesh();

        UpdateValues();
    }

    private void OnDestroy()
    {
        if (_newMesh != null)
        {
            Destroy(_newMesh);
        }
    }

    private void ScreenUtility_OnScreenResolutionChanged()
    {
        UpdateValues();
        UpdateBottomArea();
    }

    private void CreateMesh()
    {
        var mesh = _meshColliderScreenArea.sharedMesh;

        _newMesh = new Mesh();
        _newMesh.vertices = mesh.vertices;
        _newMesh.triangles = mesh.triangles.Reverse().ToArray();
        _newMesh.normals = mesh.normals.Select(x => x * -1f).ToArray();

        _meshColliderScreenArea.sharedMesh = _newMesh;
    }

    private void UpdateValues()
    {
        var bottomY = 0f;

        if (_useSafeArea)
        {
            var display = Screen.mainWindowDisplayInfo;
            float workAreaheight = display.workArea.height;
            float displayHeight = display.height;
            bottomY = 1f - workAreaheight / displayHeight;
        }

        var bottomLeft = _camera.ViewportToWorldPoint(new Vector2(0, bottomY));
        var topRight = _camera.ViewportToWorldPoint(new Vector2(1, 1));

        var bounds = new Bounds();
        bounds.SetMinMax(bottomLeft, topRight);

        var position = bounds.center;
        position.z = 0;

        var scale = bounds.size;
        scale.z = 5;

        _positionOrigin.position = position;
        _scaleOrigin.localScale = scale;
    }

    private void UpdateBottomArea()
    {
        var display = Screen.mainWindowDisplayInfo;
        float workAreaheight = display.workArea.height;
        float displayHeight = display.height;
        float upperBound = 1f - workAreaheight / displayHeight;

        var bottomLeft = _camera.ViewportToWorldPoint(new Vector2(0, 0));
        var topRight = _camera.ViewportToWorldPoint(new Vector2(1, upperBound));

        var bounds = new Bounds();
        bounds.SetMinMax(bottomLeft, topRight);

        var position = bounds.center;
        position.z = 0;

        var scale = bounds.size;
        scale.z = 1;

        _bottomArea.position = position;
        _bottomArea.localScale = scale;
    }
}
