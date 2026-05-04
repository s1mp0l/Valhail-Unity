using UnityEngine;
using UnityEngine.AI;
using Valhail.Combat;

namespace Valhail.Entity
{
    [RequireComponent(typeof(EntityController))]
    [RequireComponent(typeof(PerceptionComponent))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class AIBrain : MonoBehaviour
    {
        [SerializeField] float _attackCooldown = 1.5f;

        EntityController  _controller;
        PerceptionComponent _perception;
        NavMeshAgent      _agent;
        StatsComponent    _stats;
        CombatComponent   _combat;

        GameObject _target;
        AIState    _state = AIState.Idle;
        float      _attackTimer;

        static readonly FactionType[] HostileTargets  = { FactionType.Player, FactionType.Friendly };
        static readonly FactionType[] NeutralTargets  = { FactionType.Player, FactionType.Hostile };
        static readonly FactionType[] FriendlyTargets = { }; // never attacks

        static readonly int AttackHash = Animator.StringToHash("Attack");
        static readonly int SpeedHash  = Animator.StringToHash("Speed");
        Animator _animator;

        void Awake()
        {
            _controller = GetComponent<EntityController>();
            _perception = GetComponent<PerceptionComponent>();
            _agent      = GetComponent<NavMeshAgent>();
            _stats      = GetComponent<StatsComponent>();
            _combat     = GetComponent<CombatComponent>();
            _animator   = GetComponentInChildren<Animator>();
        }

        void Update()
        {
            if (!_controller.IsAlive)
            {
                TransitionTo(AIState.Dead);
                return;
            }

            _attackTimer -= Time.deltaTime;

            UpdateAnimator();

            switch (_state)
            {
                case AIState.Idle:   TickIdle();   break;
                case AIState.Chase:  TickChase();  break;
                case AIState.Attack: TickAttack(); break;
                case AIState.Flee:   TickFlee();   break;
            }
        }

        void UpdateAnimator()
        {
            if (_animator == null) return;
            
            float speed = 0f;
            if (_agent.hasPath && _agent.velocity.sqrMagnitude > 0.01f)
            {
                // 1.0 for walk, 2.0 for run/sprint (matching PlayerController convention)
                speed = _agent.velocity.magnitude > _agent.speed * 0.6f ? 2f : 1f;
            }
            
            _animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
        }

        // Called by EntityController when this entity takes a hit
        public void OnAttackedBy(GameObject attacker)
        {
            if (attacker == null || !_controller.IsAlive) return;

            switch (_controller.Faction)
            {
                case FactionType.Hostile:
                    // Already aggressive — just re-target if idle
                    if (_state == AIState.Idle) SetTarget(attacker);
                    break;

                case FactionType.Neutral:
                    // Aggro on first hit, attack back
                    SetTarget(attacker);
                    TransitionTo(AIState.Chase);
                    break;

                case FactionType.Friendly:
                    // Run away from whoever hit us
                    _target = attacker;
                    TransitionTo(AIState.Flee);
                    break;
            }
        }

        // ── State ticks ─────────────────────────────────────────────────────

        void TickIdle()
        {
            if (_controller.Faction == FactionType.Friendly) return;
            if (_controller.Faction == FactionType.Neutral)  return;

            // Hostile only: actively scan for targets
            var found = _perception.FindTarget(HostileTargets);
            if (found != null) { SetTarget(found); TransitionTo(AIState.Chase); }
        }

        void TickChase()
        {
            if (!TargetAlive()) { LoseTarget(); return; }

            _agent.SetDestination(_target.transform.position);

            if (_perception.InAttackRange(_target))
                TransitionTo(AIState.Attack);
        }

        void TickAttack()
        {
            if (!TargetAlive()) { LoseTarget(); return; }

            _agent.ResetPath();
            FaceTarget();

            if (!_perception.InAttackRange(_target))
            {
                TransitionTo(AIState.Chase);
                return;
            }

            if (_attackTimer <= 0f)
            {
                _attackTimer = _attackCooldown;
                if (_combat != null)
                    _combat.QueueAttack();
                else
                    _animator?.SetTrigger(AttackHash);
            }
        }

        void TickFlee()
        {
            if (_target == null) { TransitionTo(AIState.Idle); return; }

            var fleeDir = (transform.position - _target.transform.position).normalized;
            _agent.SetDestination(transform.position + fleeDir * 10f);

            // Stop fleeing once far enough
            if ((_target.transform.position - transform.position).sqrMagnitude > 100f)
            {
                _target = null;
                TransitionTo(AIState.Idle);
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        void SetTarget(GameObject target) => _target = target;

        void LoseTarget()
        {
            _target = null;
            _agent.ResetPath();
            TransitionTo(AIState.Idle);
        }

        void FaceTarget()
        {
            var dir = (_target.transform.position - transform.position).normalized;
            dir.y = 0f;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
        }

        bool TargetAlive()
        {
            if (_target == null) return false;
            var stats = _target.GetComponent<StatsComponent>();
            return stats == null || stats.IsAlive;
        }

        void TransitionTo(AIState next)
        {
            if (_state == next) return;
            _state = next;

            if (next == AIState.Dead)
                _agent.ResetPath();
        }
    }

    enum AIState { Idle, Chase, Attack, Flee, Dead }
}
