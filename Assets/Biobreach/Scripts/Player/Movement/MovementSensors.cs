using UnityEngine;

namespace Biobreach.Player
{
    // Запросы к физическому миру без выделения массивов каждый кадр.
    public sealed class MovementSensors
    {
        readonly Transform root;
        readonly CharacterController body;
        readonly PlayerMovementConfig config;
        readonly RaycastHit[] hits = new RaycastHit[48];
        readonly Collider[] overlaps = new Collider[48];

        public MovementSensors(CharacterController body, PlayerMovementConfig config)
        {
            this.body = body; this.config = config; root = body.transform;
        }

        public Vector3 Feet => root.TransformPoint(body.center) - Vector3.up * body.height * 0.5f;
        public float Radius => body.radius;
        bool Own(Collider c) => c == null || c.transform.IsChildOf(root) || c.transform == root;

        public bool Ray(Vector3 origin, Vector3 direction, float distance, out RaycastHit closest)
        {
            closest = default;
            float best = float.PositiveInfinity;
            int count = Physics.RaycastNonAlloc(origin, direction, hits, distance,
                config.environment, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (Own(hits[i].collider) || hits[i].distance >= best) continue;
                closest = hits[i]; best = hits[i].distance;
            }
            return best < float.PositiveInfinity;
        }

        public bool ClearCapsule(Vector3 feet, float height)
        {
            float r = Mathf.Max(0.05f, body.radius - 0.025f);
            height = Mathf.Max(height, 2 * r);
            int count = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * (r + 0.035f),
                feet + Vector3.up * (height - r), r, overlaps, config.environment,
                QueryTriggerInteraction.Ignore);
            if (count == overlaps.Length) return false;
            for (int i = 0; i < count; i++) if (!Own(overlaps[i])) return false;
            return true;
        }

        public bool Wall(Vector3 direction, out RaycastHit hit)
        {
            return Ray(Feet + Vector3.up * Mathf.Min(1f, body.height * 0.6f),
                direction, config.wallReach, out hit) && Mathf.Abs(hit.normal.y) < 0.22f;
        }

        public bool SideWall(out RaycastHit hit, out int side)
        {
            bool left = Wall(-root.right, out RaycastHit a);
            bool right = Wall(root.right, out RaycastHit b);
            if (left && (!right || a.distance <= b.distance))
            { hit = a; side = -1; return true; }
            hit = b; side = right ? 1 : 0; return right;
        }
    }
}
