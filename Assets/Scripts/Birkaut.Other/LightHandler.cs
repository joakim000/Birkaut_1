namespace Birkaut.Other
{

    using UnityEngine;

    public class LightHandler : MonoBehaviour
    {
        public static LightHandler Instance;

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