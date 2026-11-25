using System.IO;
using Godot;
using Godot.Collections;
using FileAccess = Godot.FileAccess;
using GodotDict = Godot.Collections.Dictionary<string, Godot.Variant>;

namespace GA.GameProgramming
{
    public class SaveSystem
    {
        public const string SaveFileExtension = ".json";
        public const string SaveDirectory = "user://saves/";
        public const string QuickSaveSlot = "QuickSave"; // Filename for the QuickSave file.

        // TODO: Is this the best way to store currently loaded data?
        public GodotDict LatestLoadData
        {
            get;
            private set;
        } = null;

        public bool QuickSave(GodotDict saveData)
        {
            return Save(QuickSaveSlot, saveData);
        }

        public GodotDict QuickLoad()
        {
            return Load(QuickSaveSlot);
        }

        /// <summary>
        /// Saves the game state to a disk.
        /// </summary>
        /// <param name="saveSlot">A file name for the save file.</param>
        /// <param name="saveData">The data to be saved.</param>
        /// <returns></returns>
        public bool Save(string saveSlot, GodotDict saveData)
        {
            string saveDirectoryPath = ProjectSettings.GlobalizePath(SaveDirectory);
            if (!DirAccess.DirExistsAbsolute(saveDirectoryPath))
            {
                DirAccess.MakeDirAbsolute(saveDirectoryPath);
            }

            string saveFilePath = saveDirectoryPath + saveSlot + SaveFileExtension;
            // Serialize save data
            string jsonData = Json.Stringify(saveData);

            using (FileAccess file = FileAccess.Open(saveFilePath, FileAccess.ModeFlags.Write))
            {
                if (file == null)
                {
                    Error error = FileAccess.GetOpenError();
                    GD.PrintErr($"Failed to open save file '{saveFilePath}' for writing. Error: {error}");
                    return false;
                }

                file.StoreString(jsonData);
                return true;
            }
        }

        public GodotDict Load(string saveSlotName)
        {
            string saveFilePath = SaveDirectory + saveSlotName + SaveFileExtension;

            if (!FileAccess.FileExists(saveFilePath))
            {
                GD.PrintErr($"Save file '{saveFilePath}' does not exist.");
                return null;
            }

            using (FileAccess saveFile = FileAccess.Open(saveFilePath, FileAccess.ModeFlags.Read))
            {
                string serializedData = saveFile.GetAsText();
                LatestLoadData = (GodotDict)Json.ParseString(serializedData);
                return LatestLoadData;
            }
        }

        public void LoadingDone()
        {
            LatestLoadData = null;
        }
    }
}