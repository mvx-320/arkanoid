using Godot;
namespace GA.GameProgramming
{
    [GlobalClass]
    public partial class SpeedBallPowerUpEffect : PowerUpEffect
    {
        [Export] private float _multiplier = 1.5f;
        public override PowerUpType PowerUpType => PowerUpType.SpeedBall;

        public override void Activate()
        {
            base.Activate();

            Level.Current.Ball.SpeedMultiplier = _multiplier;
        }

        public override void Deactivate()
        {
            base.Deactivate();

            Level.Current.Ball.SpeedMultiplier = 1.0f;
        }
    }
}
