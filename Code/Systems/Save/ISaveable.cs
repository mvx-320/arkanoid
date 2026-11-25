using Godot;
using Godot.Collections;
using GodotDict = Godot.Collections.Dictionary<string, Godot.Variant>;

namespace GA.GameProgramming
{
    public interface ISaveable
    {
        /// <summary>
        /// The ID that identifies the saved object uniquely.
        /// </summary>
        string ID { get; set; }

        // Ref: See https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/ref
        bool Save(ref GodotDict saveData);
        bool Load(GodotDict saveData);
    }
}