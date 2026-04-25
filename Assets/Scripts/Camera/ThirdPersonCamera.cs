using UnityEngine;
using Valhail.Player;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] PlayerController _player;
    [SerializeField] Transform _followPoint;

    [Header("Orbit")]
    [SerializeField] float _sensitivity  = 0.15f;
    [SerializeField] float _minPitch     = -20f;
    [SerializeField] float _maxPitch     = 60f;

    [Header("Distance")]
    [SerializeField] float _distance     = 4f;
    [SerializeField] float _heightOffset = 1.5f;

    [Header("Collision")]
    [SerializeField] LayerMask _obstructionMask = ~0;

    float _yaw;
    float _pitch = 20f;
    Vector3 _smoothVelocity;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        if (_followPoint != null)
            _yaw = _followPoint.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (_followPoint == null || _player == null) return;

        Vector2 look = _player.LookInput;
        _yaw   += look.x * _sensitivity;
        _pitch -= look.y * _sensitivity;
        _pitch  = Mathf.Clamp(_pitch, _minPitch, _maxPitch);

        Vector3 pivot      = _followPoint.position + Vector3.up * _heightOffset;
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 desiredPos  = pivot + rotation * new Vector3(0f, 0f, -_distance);

        if (Physics.SphereCast(pivot, 0.2f, (desiredPos - pivot).normalized,
            out RaycastHit hit, _distance, _obstructionMask))
        {
            desiredPos = pivot + (desiredPos - pivot).normalized * (hit.distance - 0.15f);
        }

        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPos, ref _smoothVelocity, 0.05f);
        transform.LookAt(pivot);
    }
}
