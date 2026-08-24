namespace Birkaut.Core
{

    using UnityEngine;

    public class StarfieldHandler : MonoBehaviour
    {
        public static StarfieldHandler Instance;
        public ParticleSystem starfield;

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

        void Start()
        {
            //starfield = GameObject.Find("/Starfield/ParticleSystem").GetComponent<ParticleSystem>();
            StarfieldOn(PlayerPrefs.GetInt("Starfield") == 1);
        }

        //void Update() {  }

        public bool StarfieldOn(bool on)
        {
            if (on)
            {
                starfield.gameObject.SetActive(true);
                starfield.Play();
            }
            else
            {
                starfield.Pause();
                starfield.gameObject.SetActive(false);
            }
            return true;
        }
    }
}