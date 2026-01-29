using UnityEngine;
using UnityEngine.UI;

public class Swing : MonoBehaviour
{
    [SerializeField] private Rigidbody _swingRigidbody;
    [SerializeField, Min(0)] private float _swingForce = 2f;
    [SerializeField] private Button _forwardSwingButton;
    [SerializeField] private Button _backwardSwingButton;

    private void OnEnable()
    {
        _forwardSwingButton.onClick.AddListener(SwingForward);
        _backwardSwingButton.onClick.AddListener(SwingBackward);
    }

    private void OnDisable()
    {
        _forwardSwingButton.onClick.RemoveListener(SwingForward);
        _backwardSwingButton.onClick.RemoveListener(SwingBackward);
    }

    private void SwingForward()
    {
        _swingRigidbody.AddForce(_swingRigidbody.transform.forward * _swingForce, ForceMode.Impulse);
    }

    private void SwingBackward()
    {
        _swingRigidbody.AddForce(_swingRigidbody.transform.forward * -1f * _swingForce, ForceMode.Impulse);
    }
}