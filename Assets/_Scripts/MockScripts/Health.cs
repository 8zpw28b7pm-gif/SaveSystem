using Newtonsoft.Json.Linq;
using RF.Saving;
using UnityEngine;

namespace RF.MockScripts
{
    public class Health : MonoBehaviour, ISaveable
    {
        public int health = 100;

        public object CaptureState()
        {
            return health;
        }

        public void RestoreState(object state)
        {
            // health = ((JObject)state.ser)
            health = System.Convert.ToInt32(state);
        }
    }
}