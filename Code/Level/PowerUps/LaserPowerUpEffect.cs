using Godot;
namespace GA.GameProgramming
{
    [GlobalClass]
    public partial class LaserPowerUpEffect : PowerUpEffect
    {
        // [Export] private float _multiplier = 2f;
        public override PowerUpType PowerUpType => PowerUpType.Laser;

        public override void Activate()
        {
            base.Activate();

            Level.Current.Paddle.SetLaserActive(true);
        }

        public override void Deactivate()
        {
            base.Deactivate();

            Level.Current.Paddle.SetLaserActive(false);
        }
    }
}
