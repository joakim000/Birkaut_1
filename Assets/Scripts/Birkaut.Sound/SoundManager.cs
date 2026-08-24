namespace Birkaut.Sound
{

    using System.Collections.Generic;
    using UnityEngine;

    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance;

        public List<AudioClip> sfx_ballBounceWall;
        public List<AudioClip> sfx_ballBounceBat;
        public List<AudioClip> sfx_bigBallBounceWall;
        public List<AudioClip> sfx_bigBallBounceBat;
        public List<AudioClip> sfx_launch;
        public List<AudioClip> sfx_lostBall;

        public List<AudioClip> sfx_blockDestroyed;
        public List<AudioClip> sfx_blockHit;
        public List<AudioClip> sfx_flash;
        public List<AudioClip> sfx_oneUp;
        public List<AudioClip> sfx_ballMitosis;

        public List<AudioClip> sfx_batGrow;
        public List<AudioClip> sfx_batShrink;
        public List<AudioClip> sfx_cannon;
        public List<AudioClip> sfx_sticky;
        public List<AudioClip> sfx_magnet;

        public AudioClip jingle_gameOver;
        public AudioClip jingle_levelClear;
        public AudioClip jingle_campaignClear;

        public AudioClip theme_breakFree;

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

        public AudioClip FromList(List<AudioClip> clips)
        {
            int randIndex = UnityEngine.Random.Range(0, clips.Count - 1);
            AudioClip ac = clips[randIndex];
            if (ac == null)
                Debug.Log("Pick clip from " + clips.ToString() + " count: " + clips.Count + ". RandIndex: " + randIndex + " Clip is null ");
            else
                Debug.Log("Pick clip from " + clips.ToString() + " count: " + clips.Count + ". RandIndex: " + randIndex + " Clip: " + ac.name);
            return ac;
            //return clips[UnityEngine.Random.Range(0, clips.Count-1)];
        }
    }
}