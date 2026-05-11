using UnityEngine;

namespace Valhail.Entity
{
    public class PerceptionComponent : MonoBehaviour
    {
        [SerializeField] float _sightRange  = 12f;
        [SerializeField] float _attackRange = 2f;
        [SerializeField] float _sightAngle  = 120f;
        [SerializeField] LayerMask _obstacleMask = Physics.DefaultRaycastLayers;

        readonly Collider[] _buffer = new Collider[16];

        public float AttackRange => _attackRange;

        // Returns the nearest living entity of a hostile faction, or null.
        public GameObject FindTarget(FactionType[] hostileFactions)
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, _sightRange, _buffer);

            GameObject best  = null;
            float      bestD = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                var col = _buffer[i];
                if (col.transform.root == transform.root) continue;

                var faction = col.GetComponentInParent<FactionComponent>();
                if (faction == null) continue;
                if (System.Array.IndexOf(hostileFactions, faction.Faction) < 0) continue;

                var stats = col.GetComponentInParent<StatsComponent>();
                if (stats == null || !stats.IsAlive) continue;

                var dir = col.transform.position - transform.position;
                if (!HasLineOfSight(dir)) continue;
                if (!InSightAngle(dir)) continue;

                float d = dir.sqrMagnitude;
                if (d < bestD) { bestD = d; best = col.transform.root.gameObject; }
            }

            return best;
        }

        public bool InAttackRange(GameObject target) =>
            target != null &&
            (target.transform.position - transform.position).sqrMagnitude <= _attackRange * _attackRange;

        bool HasLineOfSight(Vector3 direction)
        {
            var ray = new Ray(transform.position + Vector3.up * 0.5f, direction.normalized);
            return !Physics.Raycast(ray, direction.magnitude, _obstacleMask);
        }

        bool InSightAngle(Vector3 direction) =>
            Vector3.Angle(transform.forward, direction) <= _sightAngle * 0.5f;

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _sightRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }
    }
}
