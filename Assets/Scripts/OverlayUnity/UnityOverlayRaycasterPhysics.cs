using UnityEngine;

public class UnityOverlayRaycasterPhysics : MonoBehaviour, IUnityOverlayRaycaster
{
    [SerializeField]
    private LayerMask _layerMask;

    [SerializeField]
    private float _distance;

    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
    }

    bool IUnityOverlayRaycaster.IsActive()
    {
        return enabled;
    }

    bool IUnityOverlayRaycaster.Raycast(Vector2 mousePosition)
    {
        var ray = _camera.ScreenPointToRay(mousePosition);

        var result = Physics.Raycast(ray, _distance, _layerMask.value);

        return result;
    }
}
