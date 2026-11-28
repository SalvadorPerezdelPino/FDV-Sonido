using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField]
    private InputActionReference _moveAndSoundAction;
    [SerializeField]
    private InputActionReference _stopSoundAction;
    [SerializeField]
    private AudioSource _source;
    [SerializeField]
    private float _speed = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        _moveAndSoundAction.action.Enable();
        _stopSoundAction.action.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (_moveAndSoundAction.action.WasPressedThisFrame())
        {
            _speed = 10.0f;
            _source.Play();
        }
        if (_stopSoundAction.action.WasPressedThisFrame())
        {
            _speed = 0.0f;
            _source.Stop();
        }

        transform.Translate(_speed * Time.deltaTime, 0, 0);
    }
}
