using UnityEngine;

public enum WeightType
{
    None,
    Near,
    Far,
}

public class InteractiveHandsManager : MonoBehaviour
{
    [SerializeField]
    private float _raycastHeightOffset;

    [SerializeField]
    private float _raycastDistance;

    [SerializeField]
    private float _offsetFromPoint;

    [Range(0f, 1f)]
    [SerializeField]
    private float _farPercentage;

    [Range(0f, 1f)]
    [SerializeField]
    private float _weightFar;

    [Range(0f, 1f)]
    [SerializeField]
    private float _weightNear;

    [SerializeField]
    private InteractiveHandComponent[] _hands;

    [SerializeField]
    private float _tweenTransitionDuration;

    private Vector3 _origin;

    public float TweenTransitionDuration => _tweenTransitionDuration;

    private void Start()
    {
        foreach (var hand in _hands)
        {
            hand.SetOwner(this);
            hand.Initialize();
        }
    }

    private void Update()
    {
        _origin = RaycastOrigin();

        foreach (var hand in _hands)
        {
            UpdateHand(hand);
        }
    }

    public float GetWeight(WeightType type)
    {
        if (type == WeightType.Far)
        {
            return _weightFar;
        }

        if (type == WeightType.Near)
        {
            return _weightNear;
        }

        return 0;
    }

    private Vector3 RaycastOrigin()
    {
        return transform.position + Vector3.up * _raycastHeightOffset;
    }

    private void UpdateHand(InteractiveHandComponent hand)
    {
        var direction = transform.TransformDirection(hand.LocalDirection);

        var ray = new Ray(_origin, direction);

        var weight = WeightType.None;

        if (Physics.Raycast(ray, out var hit, _raycastDistance))
        {
            hand.Target.position = ray.GetPoint(hit.distance - _offsetFromPoint);
            hand.Target.forward = hit.normal * -1f;

            var isNear = hit.distance < _raycastDistance * _farPercentage;
            weight = isNear ? WeightType.Near : WeightType.Far;
        }

        hand.SetWeight(weight);

        var end = _origin + direction * _raycastDistance;
        Debug.DrawLine(_origin, end, Color.red);
    }
}
