using UnityEngine;
using UnityEngine.UI;

public class WindowColliderComponent : MonoBehaviour
{
    [SerializeField]
    private Text _txtTitle;

    [SerializeField]
    private Transform _positionOrigin;

    [SerializeField]
    private Transform _scaleOrigin;

    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private bool _displayText;

    public bool DisplayText
    {
        get => _displayText;
        set
        {
            _displayText = value;
            UpdateTextVisibility();
        }
    }

    private void Start()
    {
        UpdateTextVisibility();
    }

    public void UpdateDebugText(WindowDescription window)
    {
        if (!_displayText)
        {
            return;
        }

        if (_txtTitle != null)
        {
            _txtTitle.text = window.ToString();
        }
    }

    public void SetWorldPositionAndScale(Vector3 worldPosition, Vector2 scale)
    {
        _positionOrigin.transform.position = worldPosition;

        var currentScale = _scaleOrigin.localScale;
        currentScale.x = scale.x;
        currentScale.y = scale.y;
        _scaleOrigin.localScale = currentScale;
    }

    public void SetMaterial(Material material)
    {
        _meshRenderer.sharedMaterial = material;
    }

    private void UpdateTextVisibility()
    {
        if (_txtTitle != null)
        {
            _txtTitle.gameObject.SetActive(_displayText);
        }
    }
}
