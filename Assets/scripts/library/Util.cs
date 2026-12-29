using UnityEngine;

namespace Scenes.classes
{
    public class Util
    {
        public static void EnsureInitialized(object o, string propertyName = null)
        {
           if (o == null) Debug.LogError($"{propertyName ?? "<!unnamed field>"} has not been initialized.");
        }
    }
}