using UnityEngine;
using Valhail.Entity;

namespace Valhail.Entity
{
    // Temporary test target. Add to any GameObject with a Collider.
    // Shows damage in the Scene view label and logs hits to the Console.
    public class TestDummy : MonoBehaviour, IDamageable
    {
        [SerializeField] float _maxHealth = 100f;

        float _health;
        public bool IsAlive => _health > 0f;

        void Awake() => _health = _maxHealth;

        public void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;
            _health = Mathf.Max(0f, _health - info.Amount);
            Debug.Log($"[TestDummy] {gameObject.name} hit for {info.Amount} ({info.Type}). HP: {_health}/{_maxHealth}");
            if (!IsAlive)
                Debug.Log($"[TestDummy] {gameObject.name} died.");
        }

        void OnGUI()
        {
            // Shows HP above the dummy in the Game view during play mode
            Vector3 screenPos = Camera.main != null
                ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f)
                : Vector3.zero;

            if (screenPos.z > 0)
            {
                GUI.color = IsAlive ? Color.green : Color.red;
                GUI.Label(new Rect(screenPos.x - 40f, Screen.height - screenPos.y, 80f, 24f),
                    $"{_health:0}/{_maxHealth:0}");
            }
        }
    }
}
