using UnityEngine;

namespace Biobreach.Player
{
    public sealed class WallAbility
    {
        readonly PlayerMovementConfig config;
        Vector3 jumpBlockedNormal, runBlockedNormal, budgetNormal;
        float remaining, lockTime;
        public bool Active { get; private set; }
        public bool IsSliding { get; private set; }
        public int Side { get; private set; }
        public Vector3 Normal { get; private set; }
        public WallAbility(PlayerMovementConfig config) { this.config = config; }

        public void Reset()
        {
            Active = IsSliding = false;
            Side = 0;
            jumpBlockedNormal = runBlockedNormal = budgetNormal = Normal = Vector3.zero;
            remaining = lockTime = 0f;
        }

        public void Tick(float dt) { lockTime = Mathf.Max(0, lockTime - dt); }
        bool Blocked(Vector3 normal, Vector3 blocked) =>
            blocked != Vector3.zero && Vector3.Dot(normal, blocked) > 0.85f;

        public bool CanJump(Vector3 normal) => lockTime <= 0f && !Blocked(normal, jumpBlockedNormal);

        public void Jump(Vector3 normal)
        {
            jumpBlockedNormal = runBlockedNormal = normal;
            lockTime = 0.23f;
            Active = IsSliding = false;
            Side = 0;
        }

        public void Stop(bool block)
        {
            if (Active && block) runBlockedNormal = Normal;
            Active = IsSliding = false;
            Side = 0;
        }

        // Проверяем направление ввода, а не текущую скорость: отцепление
        // происходит сразу, даже если еще сохраняется импульс вдоль стены.
        bool WantsToDetach(Vector3 moveDirection, Vector3 outwardNormal)
        {
            moveDirection.y = 0f;
            if (moveDirection.sqrMagnitude < 0.0001f) return false;

            float sector = config.wallDetachSector > 0f
                ? Mathf.Clamp(config.wallDetachSector, 10f, 170f) : 90f;
            float limit = Mathf.Cos(sector * 0.5f * Mathf.Deg2Rad);
            return Vector3.Dot(moveDirection.normalized, outwardNormal) >= limit - 0.00001f;
        }

        public bool Run(bool valid, RaycastHit hit, int side, Vector3 moveDirection, float dt, out Vector3 velocity)
        {
            velocity = Vector3.zero;
            if (!valid || lockTime > 0f || Blocked(hit.normal, runBlockedNormal) ||
                Blocked(hit.normal, jumpBlockedNormal))
            {
                Stop(false);
                return false;
            }

            Vector3 normal = Vector3.ProjectOnPlane(hit.normal, Vector3.up).normalized;
            // Противоположный стене сектор запрещает как новый зацеп,
            // так и продолжение текущего. Остаток времени не сбрасывается.
            if (WantsToDetach(moveDirection, normal))
            {
                Stop(false);
                return false;
            }

            if (budgetNormal == Vector3.zero || Vector3.Dot(budgetNormal, normal) < 0.85f)
            {
                remaining = config.wallRunTime;
                budgetNormal = normal;
            }

            Normal = normal;
            Active = true;
            Side = side;
            remaining -= dt;
            // Повторное нажатие WASD после отпускания не восстанавливает время.
            if (remaining <= 0f)
            {
                Stop(true);
                return false;
            }

            Vector3 tangent = Vector3.ProjectOnPlane(moveDirection, normal);
            tangent.y = 0;
            IsSliding = tangent.sqrMagnitude < 0.04f;

            // Если ввод направлен прямо к стене, не бежим вбок:
            // небольшой прижим удерживает контакт, а PlayerMovement замедляет падение.
            velocity = (IsSliding ? Vector3.zero : Vector3.ClampMagnitude(tangent, 1f) * config.wallRunSpeed)
                - normal * 0.6f;
            return true;
        }
    }
}
