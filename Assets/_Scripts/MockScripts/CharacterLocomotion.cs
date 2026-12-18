using Newtonsoft.Json.Linq;
using RF.Saving;
using RPG.Saving;
using UnityEngine;

namespace RF.MockScripts
{
    public class CharacterLocomotion : MonoBehaviour, ISaveable
    {
        public Vector3 lastMoveDirection;

        [System.Serializable]
        public class SaveableObject
        {
            public SerializableVector3 Position;
            public SerializableVector3 LastMoveDirection;
        }

        public object CaptureState()
        {
            SaveableObject saveableObject = new SaveableObject
            {
                Position = new SerializableVector3(transform.position),
                LastMoveDirection = new SerializableVector3(lastMoveDirection)
            };
            return saveableObject;
        }

        public void RestoreState(object state)
        {
            SaveableObject saveableObject = ((JObject)state).ToObject<SaveableObject>();
            transform.position = saveableObject.Position.ToVector();
            lastMoveDirection = saveableObject.LastMoveDirection.ToVector();
        }
    }
}
