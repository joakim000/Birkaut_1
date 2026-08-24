namespace Birkaut.Other
{
    using UnityEngine;

    public class CameraHandler : MonoBehaviour
    {
        public static CameraHandler Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        //void Start() {  }

        //void Update() {  }
    }
}