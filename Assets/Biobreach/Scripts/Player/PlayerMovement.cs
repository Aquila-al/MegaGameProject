using UnityEngine;

namespace Biobreach.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMovementConfig config;
        [SerializeField] private bool trainingReset;
        PlayerMovementConfig runtimeConfig;
        CharacterController body;
        PlayerMotor motor;
        MovementSensors sensors;
        JumpAbility jump;
        DashAbility dash;
        WallAbility wall;
        SlideAbility slide;
        MantleAbility mantle;
        readonly MovementStateMachine states = new MovementStateMachine();
        Vector3 spawn;
        Quaternion spawnRotation;
        float pushTime, mantleCooldown;
        bool shortBody;
        public MovementState State => states.Current;
        public bool DashEnabled {get;set;} = true;
        public bool AirJumpEnabled {get;set;} = true;
        public int DashCharges => dash == null ? 0 : dash.Charges;
        public int MaxDashCharges => config == null ? 0 : config.dashCharges;
        public int ExtraJumps => jump == null ? 0 : jump.Extras;
        public int WallSide => wall == null || !wall.Active ? 0 : wall.Side;
        public float CurrentSpeed => motor == null ? 0 : motor.ActualHorizontal.magnitude;
        public bool FullSlideReady => slide == null || slide.FullBoostReady;
        public float HeightRatio => motor == null ? 1f : body.height / motor.StandingHeight;
        public float Roll => WallSide * (config == null ? 0 : config.cameraRoll);
        public float FovBoost => config == null ? 0 : config.speedFov *
            Mathf.Clamp01((CurrentSpeed - config.walkSpeed) / Mathf.Max(1f, config.dashSpeed - config.walkSpeed));

        // Сохраняет совместимость с ранее созданным префабом и генератором.
        public void Configure(PlayerInputReader inputReader) { input = inputReader; }
        public void ConfigureMovement(PlayerMovementConfig movementConfig) { config = movementConfig; }
        public void EnableTrainingReset() { trainingReset = true; }

        void Awake()
        {
            if (input == null) input = GetComponent<PlayerInputReader>();
            body = GetComponent<CharacterController>();
            if (config == null) config = runtimeConfig = ScriptableObject.CreateInstance<PlayerMovementConfig>();
            motor = new PlayerMotor(body);
            sensors = new MovementSensors(body, config);
            jump = new JumpAbility(config); dash = new DashAbility(config);
            wall = new WallAbility(config); slide = new SlideAbility(config);
            mantle = new MantleAbility(config, sensors, motor);
            spawn = transform.position; spawnRotation = transform.rotation;
        }

        void OnDestroy() { if (runtimeConfig != null) Destroy(runtimeConfig); }

        void SetStance(bool crouch)
        {
            if (crouch)
            {
                motor.SetHeight(config.crouchHeight); shortBody = true;
            }
            else if (!shortBody || sensors.ClearCapsule(sensors.Feet, motor.StandingHeight))
            {
                motor.SetHeight(motor.StandingHeight); shortBody = false;
            }
        }

        public void RespawnAt(Vector3 position)
        {
            spawn=position; spawnRotation=Quaternion.identity; ResetTraining();
        }

        void ResetTraining()
        {
            motor.Reset(spawn, spawnRotation);
            dash.Reset(); jump.Reset(); wall.Reset(); slide.Reset(); mantle.Cancel();
            pushTime = mantleCooldown = 0; shortBody = false;
            states.Set(MovementState.Grounded);
        }

        void Update()
        {
            if (input == null || motor == null) return;
            if (trainingReset && (input.ResetPressed || transform.position.y < spawn.y - 15f))
            { ResetTraining(); return; }
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            // isGrounded хранит результат предыдущего Move. При положительной
            // вертикальной скорости персонаж уже начал прыжок.
            bool grounded = motor.Grounded && motor.Vertical <= 0f;
            bool falling = !grounded && motor.Vertical <= -config.wallEntryFallSpeed;
            pushTime = Mathf.Max(0, pushTime - dt);
            mantleCooldown = Mathf.Max(0, mantleCooldown - dt);
            Vector2 axis = Vector2.ClampMagnitude(input.Move, 1f);
            Vector3 wish = transform.right * axis.x + transform.forward * axis.y;
            dash.Recharge(dt);
            jump.Tick(grounded, input.JumpPressed, dt);
            slide.ObserveSpeed(motor.ActualHorizontal.magnitude, grounded, dt);
            wall.Tick(dt);
            if (grounded && !mantle.Active) wall.Reset();

            if (mantle.Active)
            {
                states.Set(MovementState.Mantle);
                mantle.Step(dt);
                if (!mantle.Active) mantleCooldown = 0.3f;
                return;
            }

            // Рывок имеет приоритет, но не прерывает подтягивание.
            if (DashEnabled && input.DashPressed && dash.Start(wish.sqrMagnitude > 0.01f ? wish : transform.forward))
            {
                slide.Cancel(); wall.Stop(false); motor.Vertical = 0; pushTime = 0;
            }

            if (dash.Active)
            {
                states.Set(MovementState.Dash);
                SetStance(input.CrouchHeld);
                motor.Horizontal = dash.Direction * config.dashSpeed;
                motor.Vertical = grounded ? -2f : 0f;
                motor.Tick(dash.Step(dt));
                if ((motor.LastCollision & CollisionFlags.Sides) != 0) dash.Cancel();
                if (!dash.Active) motor.Horizontal = dash.Direction * config.sprintSpeed;
                return;
            }

            // Подтягивание не перехватывает восходящую фазу прыжка или нажатие Space.
            if (falling && !jump.Buffered && !wall.Active && axis.y > 0.2f && mantleCooldown <= 0 && pushTime <= 0 &&
                !input.CrouchHeld && mantle.CanStart(transform.forward))
            {
                SetStance(false);
                if (!shortBody)
                {
                    jump.ConsumeBuffer(); slide.Cancel(); wall.Stop(false);
                    mantle.Start(); states.Set(MovementState.Mantle); mantle.Step(dt); return;
                }
            }

            RaycastHit wallHit = default;
            int side = 0;
            bool nearbyWall = !grounded && (falling || wall.Active) &&
                (input.MovementHeld || jump.Buffered) &&
                sensors.NearbyWall(wall.Active ? wall.Normal : Vector3.zero, out wallHit, out side);
            bool jumped = false;
            // Пока доступен обычный/койот-прыжок, стена не перехватывает его.
            // От стены отталкиваемся при снижении либо во время WallRun.
            if (!grounded && (falling || wall.Active) && jump.Buffered &&
                !jump.CanGroundJump(grounded) && pushTime <= 0)
            {
                RaycastHit hit = wallHit;
                bool canWallJump = nearbyWall && wall.CanJump(hit.normal);
                if (canWallJump)
                {
                    jump.ConsumeWallJump(); wall.Jump(hit.normal);
                    motor.Horizontal = hit.normal * config.wallJumpOut + wish * 2f;
                    motor.Horizontal.y = 0; motor.Vertical = config.wallJumpUp;
                    pushTime = 0.23f; jumped = true;
                }
            }

            if (input.CrouchPressed && grounded && !jump.Buffered && !slide.Active)
                slide.Start(motor.ActualHorizontal);
            if (!grounded || !input.CrouchHeld) slide.Cancel();
            SetStance(input.CrouchHeld || slide.Active);

            if (!jumped && (AirJumpEnabled || jump.CanGroundJump(grounded)) && jump.TryNormal(grounded, out float up))
            {
                // Под низким потолком коллайдер не увеличивается принудительно.
                slide.Cancel(); wall.Stop(false); motor.Vertical = up;
                jumped = true;
            }

            // На любой WASD в воздухе при снижении можно зацепиться за стену.
            // Если ввод вдоль поверхности — бег; если поперек — скольжение вниз.
            Vector3 releasedNormal = wall.Active ? wall.Normal : Vector3.zero;
            if (!grounded && (falling || wall.Active) && !jumped && pushTime <= 0 &&
                !shortBody && input.MovementHeld &&
                wall.Run(nearbyWall, wallHit, side, wish, dt, out Vector3 wallVelocity))
            {
                states.Set(wall.IsSliding ? MovementState.WallSlide : MovementState.WallRun);
                motor.Horizontal = wallVelocity;
                motor.Vertical = -(config.wallSlideFallSpeed > 0f ? config.wallSlideFallSpeed : 1.2f);
                motor.Tick(dt); return;
            }
            if (wall.Active) wall.Stop(false);
            // После отпускания клавиш убираем только прижим к стене,
            // чтобы не сохранять его как обычный воздушный импульс.
            float inwardSpeed = Vector3.Dot(motor.Horizontal, releasedNormal);
            if (inwardSpeed < 0f) motor.Horizontal -= releasedNormal * inwardSpeed;

            if (slide.Active && !jumped)
            {
                states.Set(MovementState.Slide);
                motor.Horizontal = slide.Step(dt);
            }
            else
            {
                float speed = shortBody ? config.crouchSpeed : input.SprintHeld ? config.sprintSpeed : config.walkSpeed;
                if (pushTime <= 0)
                {
                    Vector3 target = wish * speed;
                    // В воздухе без ввода сохраняем импульс.
                    if (grounded || axis.sqrMagnitude > 0.01f)
                        motor.Horizontal = Vector3.MoveTowards(motor.Horizontal, target,
                            (grounded ? config.groundAcceleration : config.airAcceleration) * dt);
                }
                states.Set(!grounded || jumped ? MovementState.Airborne :
                    shortBody ? MovementState.Crouch : input.SprintHeld && axis.sqrMagnitude > 0.01f ?
                    MovementState.Sprint : MovementState.Grounded);
            }

            if (grounded && !jumped && motor.Vertical < 0) motor.Vertical = -2f;
            motor.Vertical = Mathf.Max(-40f, motor.Vertical - config.gravity * dt);
            motor.Tick(dt);
        }
    }
}
