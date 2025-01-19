using UnityEngine;

public interface IUnityOverlayRaycaster
{
    bool IsActive();

    bool Raycast(Vector2 mousePosition);
}
