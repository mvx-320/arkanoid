using Godot;
using System;
using System.Collections.Generic;
using GA.GameProgramming.Common;
using GodotDict = Godot.Collections.Dictionary<string, Godot.Variant>;


namespace GA.GameProgramming
{
	public partial class Level : Node2D, ISaveable
	{
		#region Statics
		public static Level Current
		{
			get;
			private set;
		}
		#endregion Statics


		[Export] private Paddle _paddle = null;
		[Export] private Ball _ball = null;
		[Export] private int _wallWidth = 0;
		// [Export] private Node2D _levelContent = null;
		[Export] private LevelBlockMapping _levelBlockMapping = null;
		[Export] private int _levelId = 1; // TODO: Move this to GameManager!

		private int _blockCount = 0;
		private Dictionary<string, Block> _blocks = new Dictionary<string, Block>();

		public Paddle Paddle { get { return _paddle; } }
		public Ball Ball { get { return _ball; } }
		public int WallWidth { get { return _wallWidth; } }

		public Vector2 WindowSize
		{
			get
			{
				return GetViewport().GetVisibleRect().Size;
			}
		}

		public EffectPlayer EffectPlayer
		{
			get;
			private set;
		}

		public PowerUpManager PowerUpManager { get; private set; }

		[Export] public string ID { get; set; } = new System.Guid().ToString();

        public override void _EnterTree()
        {
            GameManager.Instance.LivesChanged += OnLivesChanged;
        }
        public override void _ExitTree()
        {
			GameManager.Instance.LivesChanged -= OnLivesChanged;
        }
		private void OnLivesChanged(int lives)
		{
			if (lives <= 0)
			{
				// Game over, so reset the level.
				GD.Print("Game Over! Resetting the level.");
				if (Ball != null)
				{
					Ball.QueueFree();
					_ball = null;
				}
			}
		}

		public override void _Ready()
		{
			Current = this;

			if (_paddle == null)
			{
				_paddle = this.GetNode<Paddle>();
				// Same as this
				// _paddle = NodeExtensions.GetNode<Paddle>(this);
			}

			if (_ball == null)
			{
				_ball = this.GetNode<Ball>("Ball");
			}

			EffectPlayer = this.GetNode<EffectPlayer>();
			if (EffectPlayer == null)
			{
				GD.PushError("No EffectPlayer found from the scene.");
			}
			
			PowerUpManager = this.GetNode<PowerUpManager>();
			
			InstantiateLevel();
			/*
			IList<Ball> balls = this.GetNodes<Ball>(recursive:true);
			GD.Print($"Found {balls.Count} balls.");
			*/

			// GameManager.Instance.Respawn += _ball.Reset;
			// GameManager.Instance.GameOver += OnGameOver;

			// PackedScene scene = GD.Load<PackedScene>("res://Scenes/Levels/LevelContent.tscn");
			// Node content = scene.Instantiate();
			// AddChild(content);
			GodotDict loadData = GameManager.Instance.SaveSystem.LatestLoadData;
			if (loadData != null)
			{
				Load(loadData);
				GameManager.Instance.SaveSystem.LoadingDone();
			}
		}

        public override void _Input(InputEvent @event)
		{
			if (@event.IsActionPressed(Config.PauseActionName))
			{
				GameManager.Instance.ChangeState(GameStateType.Pause);
			}
		}

		private void InstantiateLevel()
		{
			if (_levelBlockMapping == null)
			{
				GD.PrintErr("LevelBlockMapping is not assigned.");
				return;
			}

			int levelId = GameManager.Instance.CurrentLevelId;

			PackedScene levelBlocksScene = _levelBlockMapping.GetLevelBlocks(levelId);
			if (levelBlocksScene == null)
			{
				GD.PrintErr($"No level blocks found for level {levelId}.");
				return;
			}

			Node2D levelBlocksInstance = levelBlocksScene.Instantiate() as Node2D;
			if (levelBlocksInstance == null)
			{
				GD.PrintErr($"Failed to instantiate level blocks for level {_levelId}.");
				return;
			}
			AddChild(levelBlocksInstance);
		
			foreach (Block block in levelBlocksInstance.GetNodes<Block>(recursive: true))
			{
				_blockCount++;
				block.BlockDestroyed += OnBlockDestroyed;
			}
			GD.Print($"Loaded blocks for level {levelId}, block count: {_blockCount}");
		}

		public bool Save(ref GodotDict saveData)
		{
			saveData["LevelId"] = GameManager.Instance.CurrentLevelId;

			var objects = new GodotDict();

			foreach (ISaveable saveable in GetSaveables()) 
			{
				var data = new GodotDict();
				if (saveable.Save(ref data))
				{
					objects[saveable.ID] = Variant.From(data);
				}
			}

			saveData["Objects"] = Variant.From(objects);
			return true;
		}

		public bool Load(GodotDict saveData)
		{
			//if (saveData["LevelId"].AsInt32() != GameManager.Instance.CurrentLevelId)
			if (saveData.TryGetValue("LevelId", out Variant levelId)
				&& levelId.AsInt32() != GameManager.Instance.CurrentLevelId)
			{
				GD.PushError("Save belongs to a different level, aborting load.");
				return false;
			}

			var objects = saveData["Objects"].AsGodotDictionary<string, Variant>();
			_blockCount = 0;

			foreach (ISaveable saveable in GetSaveables())
			{
				GD.Print($"{saveable.ID} in save: {objects.ContainsKey(saveable.ID)}");

				if (objects.TryGetValue(saveable.ID, out Variant data))
				{
					saveable.Load(data.AsGodotDictionary<string, Variant>());

					if (saveable is Block) { _blockCount++; }
				}
				else if (saveable is Block block)
				{
					// Not in the save file, so this block was already destroyed
					block.QueueFree();
				}
			}
			return true;
		}

		private List<ISaveable> GetSaveables()
		{
			var list = new List<ISaveable>();
			Collect(this, list);
			return list;
		}

		private static void Collect(Node node, List<ISaveable> list)
		{
			foreach (Node child in node.GetChildren())
			{
				if (child is ISaveable saveable) { list.Add(saveable); }
				Collect(child, list);
			}
		}

		private void OnBlockDestroyed(Block block)
		{
			_blockCount--;
			SpawnPowerUpFromBlock(block);

			if (_blockCount > 0) return;

			bool isLastLevel = !_levelBlockMapping.HasLevel(GameManager.Instance.CurrentLevelId + 1);
			GD.Print($"Level {GameManager.Instance.CurrentLevelId}, is {(isLastLevel ? "" : "not")} the last level.");
			GameManager.Instance.CompleteLevel(isLastLevel);
		}

		/// <summary>
		/// Spawns a power-up based on the block's specific settings.
		/// This allows level designers to control power-up spawning per block.
		/// </summary>
		/// <param name="block">The block that was destroyed</param>
		private void SpawnPowerUpFromBlock(Block block)
		{
			PowerUpType powerUpToSpawn = PowerUpType.None;

			// Check if block has a guaranteed power-up
			if (block.GuaranteedPowerUp != PowerUpType.None)
			{
				powerUpToSpawn = block.GuaranteedPowerUp;
			}
			// Check if block has a chance-based power-up
			else if (block.PowerUpChance > 0 && GD.Randf() <= block.PowerUpChance)
			{
				int powerUpCount = Enum.GetNames<PowerUpType>().Length;
				int randomIndex = GD.RandRange(1, powerUpCount - 1);
				powerUpToSpawn = (PowerUpType)randomIndex;
			}

			// Spawn the power-up if one was selected
			if (powerUpToSpawn != PowerUpType.None)
			{
				PowerUpManager.SpawnPowerUp(block.GlobalPosition, powerUpToSpawn);
			}
		}
		
		private void OnGameOver()
		{
			_ball.QueueFree();
			_paddle.QueueFree();
			GD.Print("Game Over!");
		}
	}
}
