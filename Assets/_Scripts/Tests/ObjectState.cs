using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RF.Tests.Saving
{
    public class ObjectState : MonoBehaviour
    {
        private const string DATA_PATH = "Saves/saveFile.txt";

        [SerializeField] private string firstName;
        [SerializeField] private int age;

        private void Update()
        {
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Save();
            }

            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                Load();
            }
        }

        public class SaveableObject
        {
            public Vector3 Position;
            public string FirstName;
            public int Age;
        }

        private void Save()
        {
            Debug.Log("Save");
            // Path.Combine(string, string)
            // Application.dataPath
            // Application.persistentDataPath

            // File.WriteAllText

            SaveableObject saveableObject = new SaveableObject
            {
                Position = transform.position,
                FirstName = firstName,
                Age = age
            };

            string json = JsonUtility.ToJson(saveableObject);
            File.WriteAllText(Path.Combine(Application.dataPath, DATA_PATH), json);
        }

        private void Load()
        {
            Debug.Log("Load");
            string json = File.ReadAllText(Path.Combine(Application.dataPath, DATA_PATH));
            SaveableObject saveableObject = JsonUtility.FromJson<SaveableObject>(json);

            firstName = saveableObject.FirstName;
            age = saveableObject.Age;
            transform.position = saveableObject.Position;
        }
    }
}
