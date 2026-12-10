using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Z3.Utils
{
    /// <summary>
    /// Temporary
    /// </summary>
    [NoAutoStaticsCleanup]
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour 
    {
        protected static T Instance { get; private set; }

        protected void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError($"There already have a instances of {typeof(T).Name}, Current: {Instance.gameObject} and new {gameObject}");
                return;
            }

            Instance = this as T;
            AfterAwake();
        }

        protected virtual void AfterAwake() { }

        protected virtual void OnDestroy()
        {
            Instance = null;
        }
    }
}
