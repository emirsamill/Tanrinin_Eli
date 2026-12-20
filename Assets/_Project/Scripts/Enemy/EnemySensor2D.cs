using UnityEngine;

namespace TanrininEli.Enemy
{
    /// <summary>
    /// Top-Down 2D algi yaricapi ve Obstacle katmani uzerinden Line-of-Sight (gorus hatti) kontrolu.
    /// </summary>
    public sealed class EnemySensor2D : MonoBehaviour
    {
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private LayerMask obstacleLayers;

        private readonly Collider2D[] _scanBuffer = new Collider2D[8];
        private ContactFilter2D _targetFilter;

        public Transform CurrentTarget { get; private set; }
        public bool HasTarget => CurrentTarget != null;
        public Vector2 TargetPosition => CurrentTarget != null ? (Vector2)CurrentTarget.position : (Vector2)transform.position;
        public float DistanceToTarget => CurrentTarget != null
            ? Vector2.Distance(transform.position, CurrentTarget.position)
            : float.PositiveInfinity;
        public bool HasLineOfSight { get; private set; }

        private void Awake()
        {
            _targetFilter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = targetLayers,
                useTriggers = true
            };
        }

        public void SetTarget(Transform target)
        {
            CurrentTarget = target;
        }

        public void Refresh(float detectionRadius, float loseTargetRadius)
        {
            Vector2 origin = transform.position;

            if (CurrentTarget == null)
            {
                _targetFilter.SetLayerMask(targetLayers);
                int count = Physics2D.OverlapCircle(origin, detectionRadius, _targetFilter, _scanBuffer);
                float bestDistSqr = float.PositiveInfinity;
                Transform nearest = null;

                for (int i = 0; i < count; i++)
                {
                    Collider2D col = _scanBuffer[i];
                    if (col == null || col.transform == transform)
                    {
                        continue;
                    }

                    float distSqr = ((Vector2)col.transform.position - origin).sqrMagnitude;
                    if (distSqr < bestDistSqr)
                    {
                        bestDistSqr = distSqr;
                        nearest = col.transform;
                    }
                }

                CurrentTarget = nearest;
            }
            else if (Vector2.Distance(origin, CurrentTarget.position) > loseTargetRadius * 1.25f)
            {
                // Hedef takip sinirinin cok disina ciktiysa referansi temizle.
                CurrentTarget = null;
            }

            if (CurrentTarget == null)
            {
                HasLineOfSight = false;
                return;
            }

            RaycastHit2D wallHit = Physics2D.Linecast(origin, CurrentTarget.position, obstacleLayers);
            HasLineOfSight = wallHit.collider == null;
        }
    }
}
