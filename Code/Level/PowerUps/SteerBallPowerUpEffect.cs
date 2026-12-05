using Godot;
namespace GA.GameProgramming
{
    [GlobalClass]
    public partial class SteerBallPowerUpEffect : PowerUpEffect
    {
        public override PowerUpType PowerUpType => PowerUpType.SteerBall;

        public override void Activate()
        {
            base.Activate();

            Level.Current.Ball.IsSteerable = true;
        }

        public override void Deactivate()
        {
            base.Deactivate();

            Level.Current.Ball.IsSteerable = false;
        }
    }
}
