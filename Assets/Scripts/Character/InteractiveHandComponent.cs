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

    public Vector3 LocalDirection => _localDirection;

    public Transform Target => _target;

    public void SetWeight(WeightType type)
    {
        _rig.weight = _manager.GetWeight(type);
    }

    public void SetOwner(InteractiveHandsManager manager)
    {
        _manager = manager;
    }
}
