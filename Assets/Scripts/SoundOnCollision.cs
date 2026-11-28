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

    private Vector2 _direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction.action.Enable();
    }

    void Update()
    {
        _direction = _moveAction.action.ReadValue<Vector2>();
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
