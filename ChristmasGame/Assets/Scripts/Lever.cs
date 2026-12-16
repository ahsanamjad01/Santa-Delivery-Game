using UnityEngine;
using UnityEngine.Events;

public class Lever : MonoBehaviour
{
    [SerializeField] private UnityEvent LeverActivated;
    [SerializeField] private UnityEvent LeverDeactivated;
    [SerializeField] private HingeJoint _hingeJoint;

    private bool _isActivated;

    void Start()
    {
        _hingeJoint.useSpring = true;
    }

    void Update()
    {
        float currentAngle = _hingeJoint.angle;
        JointSpring tempSpring = _hingeJoint.spring;

        if (currentAngle > 25f)
        {
            tempSpring.targetPosition = 50f;
            if (!_isActivated)
            {
                _isActivated = true;
                LeverActivated?.Invoke();
            }
        }
        else if (currentAngle < -25f)
        {
            tempSpring.targetPosition = -50f;
            if (_isActivated)
            {
                _isActivated = false;
                LeverDeactivated?.Invoke();
            }
        }

        _hingeJoint.spring = tempSpring;
    }
}
