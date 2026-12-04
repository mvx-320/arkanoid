using Godot;
using Godot.Collections;
using System;
using GodotDict = Godot.Collections.Dictionary<string, Godot.Variant>;

namespace GA.GameProgramming
{
	[Tool]
	public partial class Block : StaticBody2D, ISaveable
	{
		[Signal] public delegate void BlockDestroyedEventHandler(Block block);
		[Export] private int _score = 10;
		[Export] private float _powerUpChance = 0.3f; // Range [0, 1]
		[Export] private PowerUpType _guarantieedPowerUp = PowerUpType.None;
		public string ID { get; set; }

		public float PowerUpChance => _powerUpChance;
		public PowerUpType GuaranteedPowerUp => _guarantieedPowerUp;

        public override void _Ready()
        {
			     // Same level scene gives the same IDs on every start
				 ID = $"{GetParent().Name}/{Name}";
        }

		public void Hit()
		{
			// Should be called whenever a ball hits the block. 
			// For now all blocks are destroyed in one hit.
			// TODO: Implement health functionality to enable multiple hit support.
			GD.Print($"Block hit! Score: {_score}");
		
			GameManager.Instance.AddScore(_score);
			EmitSignal(SignalName.BlockDestroyed, this);
			QueueFree();
		}

		public bool Save(ref GodotDict saveData)
		{
			saveData["Alive"] = true; // destroyed blocks are freed and therefore not saved at all
			return true;
		}

		public bool Load(GodotDict saveData) => true;
	}
}