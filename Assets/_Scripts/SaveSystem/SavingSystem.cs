using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

namespace RF.Saving
{
    public class SavingSystem : MonoBehaviour
    {

        public void Save(string saveFile)
        {
            string path = GetPathFromSaveFile(saveFile);
            string json = JsonConvert.SerializeObject(CaptureState(), Formatting.Indented);
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            File.WriteAllText(path, json);
        }

        public void Load(string saveFile)
        {
            string path = GetPathFromSaveFile(saveFile);

            if (!File.Exists(path)) return;

            string json = File.ReadAllText(path);
            var state = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

            RestoreState(state);
        }

        private object CaptureState()
        {
            Dictionary<string, object> state = new Dictionary<string, object>();
            foreach (SaveableEntity saveable in FindObjectsByType<SaveableEntity>())
            {
                state[saveable.GetUniqueIdentifier()] = saveable.CaptureState();
            }
            return state;
        }

        private void RestoreState(object state)
        {
            Debug.Log("SavingSystem - RestoreState()");
            Dictionary<string, object> stateDict = (Dictionary<string, object>)state;
            foreach (SaveableEntity saveable in FindObjectsByType<SaveableEntity>())
            {
                saveable.RestoreState(stateDict[saveable.GetUniqueIdentifier()]);
            }
        }

        private string GetPathFromSaveFile(string saveFile)
        {
            return Path.Combine(Application.dataPath, "Saves/" + saveFile + ".txt");
        }
    }
}
