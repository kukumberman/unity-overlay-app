using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityOverlayRaycasterUI : MonoBehaviour, IUnityOverlayRaycaster
{
    private PointerEventData _pointerEventData = null;
    private readonly List<RaycastResult> _resultAppendList = new();

    private void Start()
    {
        _pointerEventData = new PointerEventData(null);
    }

    bool IUnityOverlayRaycaster.IsActive()
    {
        return enabled;
    }

    bool IUnityOverlayRaycaster.Raycast(Vector2 mousePosition)
    {
        if (_pointerEventData == null)
        {
            return false;
        }

        // Dima: IsPointerOverGameObject always returns false if app is not focused
        // because of UnityEngine.EventSystems.StandaloneInputModule.ShouldIgnoreEventsOnNoFocus

        var hasInteraction = EventSystem.current.IsPointerOverGameObject();

        _pointerEventData.position = mousePosition;

        _resultAppendList.Clear();

        EventSystem.current.RaycastAll(_pointerEventData, _resultAppendList);

        return _resultAppendList.Count > 0;
    }
}
