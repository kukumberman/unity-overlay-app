using PrimeTween;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class InteractiveHandComponent : MonoBehaviour
{
    [SerializeField]
    private Rig _rig;

    [SerializeField]
    private Vector3 _localDirection;

    [SerializeField]
    private Transform _target;

    private InteractiveHandsManager _manager;
    private WeightType _weightType;
    private float _targetWeight;
    private Tween _tween;

    public Vector3 LocalDirection => _localDirection;

    public Transform Target => _target;

    public void SetWeight(WeightType type)
    {
        if (type == _weightType)
        {
            return;
        }

        _weightType = type;
        _targetWeight = _manager.GetWeight(_weightType);

        RunTween();
    }

    public void SetOwner(InteractiveHandsManager manager)
    {
        _manager = manager;
    }

    public void Initialize()
    {
        _rig.weight = 0;
        _weightType = WeightType.None;
    }

    private void RunTween()
    {
        if (_tween.isAlive)
        {
            _tween.Stop();
        }

        _tween = Tween.Custom(
            _rig.weight,
            _targetWeight,
            _manager.TweenTransitionDuration,
            (value) => _rig.weight = value
        );
    }
}
