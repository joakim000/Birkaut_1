namespace Birkaut.Other
{
    using UnityEngine;

    public class EventSystemHandler : MonoBehaviour
    {
        public static EventSystemHandler Instance;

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