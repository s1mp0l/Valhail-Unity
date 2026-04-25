using System.Collections.Generic;
using UnityEngine;
using Valhail.Entity;

namespace Valhail.Combat
{
    [RequireComponent(typeof(Collider))]
    public class HitboxComponent : MonoBehaviour
    {
        Collider _collider;
        DamageInfo _pendingDamage;
        readonly HashSet<GameObject> _hitThisSwing = new();

        void Awake()
        {
            _collider = GetComponent<Collider>();
            _collider.isTrigger = true;
            _collider.enabled = false;
        }

        public void Activate(DamageInfo damageInfo)
        {
            _pendingDamage = damageInfo;
            _hitThisSwing.Clear();
            _collider.enabled = true;
        }

        public void Deactivate()
        {
            _collider.enabled = false;
            _hitThisSwing.Clear();
        }

        void OnTriggerEnter(Collider other)
        {
            // skip anything in the attacker's own hierarchy
            if (other.transform.root == transform.root) return;
            if (_hitThisSwing.Contains(other.gameObject)) return;

            var damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null) return;

            _hitThisSwing.Add(other.gameObject);
            damageable.TakeDamage(_pendingDamage);
        }
    }
}
