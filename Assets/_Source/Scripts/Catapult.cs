using UnityEngine;
using UnityEngine.UI;

public class Catapult : MonoBehaviour
{
    [SerializeField] private Rigidbody _spoonRigidbody;
    [SerializeField] private SpringJoint _launchSpring;
    [SerializeField] private SpringJoint _tensiontSpring;
    [SerializeField, Min(0)] private float _springLaunchForce = 10f;
    [SerializeField, Min(0)] private float _springTensionForce = 2f;
    [SerializeField] private Button _launchButton;

    private bool _isTensed = true;

    private void Start()
    {
        ConfigureSpring(_launchSpring, 0f);
        ConfigureSpring(_tensiontSpring, _springTensionForce);
    }

    private void OnEnable()
    {
        _launchButton.onClick.AddListener(LaunchInTwoStep);
    }

    private void OnDisable()
    {
        _launchButton.onClick.RemoveListener(LaunchInTwoStep);
    }

    private void LaunchInTwoStep()
    {
        _spoonRigidbody.WakeUp();
        if (_isTensed == false)
        {
            ConfigureSpring(_launchSpring, 0f);
            ConfigureSpring(_tensiontSpring, _springTensionForce);
        }
        else
        {
            ConfigureSpring(_launchSpring, _springLaunchForce);
            ConfigureSpring(_tensiontSpring, 0f);
        }

        _isTensed = !_isTensed;
    }

    private void ConfigureSpring(SpringJoint spring, float force)
    {
        spring.spring = force;
    }
}