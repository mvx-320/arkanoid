using Godot;
using System;

namespace GA.GameProgramming
{
	[GlobalClass]
	public partial class Laser : Area2D
	{

        public override void _Ready()
        {
            BodyEntered += OnBodyEntered;
            SetActive(false);
        }

        public void SetActive(bool active)
        {
            Visible = active;
            SetDeferred(Area2D.PropertyName.Monitoring, active);
        }

        private void OnBodyEntered(Node2D body)
        {
			// GD.Print($"Laser touched: {body.Name} ({body.GetType().Name})");

            if (body is Block block)
            {
                block.Hit();
            }
        }
	}
}
