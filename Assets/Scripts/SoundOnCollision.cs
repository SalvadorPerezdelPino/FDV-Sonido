using UnityEngine;
using UnityEngine.InputSystem;

public class SoundOnCollision : MonoBehaviour
{
    [SerializeField]
    private float _speed = 5.0f;
    [SerializeField]
    private InputActionReference _moveAction;
    [SerializeField]
    private Rigidbody _rb;
    [SerializeField]
    private AudioSource _source;
    [SerializeField]
    private AudioSource _stepSource;
    [SerializeField]
    private float _stepDistance = 1.0f;

    private Vector2 _direction;
    private Vector3 _lastStepPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction.action.Enable();
        _lastStepPosition = transform.position;
    }

    void Update()
    {
        _direction = _moveAction.action.ReadValue<Vector2>();
        if (Vector3.Distance(transform.position, _lastStepPosition) > _stepDistance)
        {
            _stepSource.Play();
            _lastStepPosition = transform.position;
        }
    }
  // Update is called once per frame
    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector3(_direction.x, 0, _direction.y).normalized * _speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Sphere"))
        {
            float volume = collision.relativeVelocity.magnitude / 5.0f;
            _source.volume = volume;
            _source.Play();
        }
    }
}
