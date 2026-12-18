using UnityEngine;
using UnityEngine.InputSystem;

namespace RF.Saving
{
    [System.Serializable]
    public class SavingWrapper : MonoBehaviour
    {
        private const string defaultSaveFile = "save";

        private void Update()
        {
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                GetComponent<SavingSystem>().Save(defaultSaveFile);
            }
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                GetComponent<SavingSystem>().Load(defaultSaveFile);
            }
        }
    }
}
