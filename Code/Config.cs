using Godot;
using System;

namespace GA.GameProgramming
{
	public partial class Config 
	{
		public const float MaxSpeed = 500f;
		public const float MinSpeed = 0f;
		public const int MaxLives = 99;
		public const int StartLives = 3;
		public const string PauseActionName = "Pause";
		public const int MinResolutionWidth = 640;
		public const int MinResolutionHeight = 360;
		public const string QuickSaveAction = "QuickSave";
		public const string QuickLoadAction = "QuickLoad";
	}
}