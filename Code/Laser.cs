using Godot;
using System;

namespace GA.GameProgramming
{
	[GlobalClass]
	public partial class Laser : Area2D
	{
		[Export] private float _duration = 0.1f;

        public override void _Ready()
        {
            BodyEntered += OnBodyEntered;
            SetActive(false);
        }

        public async void Fire()
        {
            SetActive(true);
            await ToSignal(GetTree().CreateTimer(_duration), SceneTreeTimer.SignalName.Timeout);
            if (IsInstanceValid(this))
            {
                SetActive(false);
            }
        }

        private void SetActive(bool active)
        {
            Visible = active;
            SetDeferred(Area2D.PropertyName.Monitoring, active);
        }

        private void OnBodyEntered(Node2D body)
        {
            if (body is Block block)
            {
                block.Hit();
            }
        }
	}
}
