using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField]
    private InputActionReference _moveFastAction;
    [SerializeField]
    private float _speed = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        _moveFastAction.action.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (_moveFastAction.action.WasPressedThisFrame())
        {
            _speed = 10.0f;
        }

        transform.Translate(_speed * Time.deltaTime, 0, 0);
    }
}
