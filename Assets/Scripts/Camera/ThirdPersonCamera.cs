using UnityEngine;

/// <summary>Orbital third-person camera with obstacle avoidance.</summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private ValhailController player;
    [SerializeField] private Transform followPoint;

    [Header("Orbit")]
    [SerializeField] private float sensitivity  = 0.15f;
    [SerializeField] private float minPitch     = -20f;
    [SerializeField] private float maxPitch     = 60f;

    [Header("Distance")]
    [SerializeField] private float distance     = 4f;
    [SerializeField] private float heightOffset = 1.5f;

    [Header("Collision")]
    [SerializeField] private LayerMask obstructionMask = ~0;

    private float _yaw;
    private float _pitch = 20f;
    private Vector3 _smoothVelocity;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        if (followPoint != null)
            _yaw = followPoint.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (followPoint == null || player == null) return;

        Vector2 look = player.LookInput;
        _yaw   += look.x * sensitivity;
        _pitch -= look.y * sensitivity;
        _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);

        Vector3 pivot = followPoint.position + Vector3.up * heightOffset;
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 desiredPos  = pivot + rotation * new Vector3(0f, 0f, -distance);

        // Obstacle avoidance: pull camera in if something blocks the line to character
        if (Physics.SphereCast(pivot, 0.2f, (desiredPos - pivot).normalized,
            out RaycastHit hit, distance, obstructionMask))
        {
            desiredPos = pivot + (desiredPos - pivot).normalized * (hit.distance - 0.15f);
        }

        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPos, ref _smoothVelocity, 0.05f);
        transform.LookAt(pivot);
    }
}
