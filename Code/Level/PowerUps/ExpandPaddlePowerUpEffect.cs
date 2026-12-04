using Godot;
namespace GA.GameProgramming
{
    [GlobalClass]
    public partial class ExpandPaddlePowerUpEffect : PowerUpEffect
    {
        [Export] private float _multiplier = 2f;
        public override PowerUpType PowerUpType => PowerUpType.ExpandPaddle;

        // public override void ApplyEffect()
        // {
        //     Paddle paddle = GetNode<Paddle>("/root/Main/Paddle");
        //     paddle.Expand(_widthMultiplier);
        // }

        // public override void RemoveEffect()
        // {
        //     Paddle paddle = GetNode<Paddle>("/root/Main/Paddle");
        //     paddle.Shrink(_widthMultiplier);
        // }

        public override void Activate()
        {
            base.Activate();

            Level.Current.Paddle.Expand(_multiplier);
        }

        public override void Deactivate()
        {
            base.Deactivate();

            Level.Current.Paddle.Shrink(_multiplier);
        }
    }
}
