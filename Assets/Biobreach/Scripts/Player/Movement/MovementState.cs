namespace Biobreach.Player
{
    public enum MovementState { Grounded, Sprint, Airborne, Dash, WallRun, Slide, Crouch, Mantle, WallSlide }

    // Одно активное состояние в каждый момент, приоритеты задает PlayerMovement.
    public sealed class MovementStateMachine
    {
        public MovementState Current { get; private set; }
        public void Set(MovementState state) { Current = state; }
    }
}
