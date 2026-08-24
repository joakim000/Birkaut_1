namespace Birkaut.Core
{

    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using Birkaut.Data;
    using Birkaut.MagicNumbers;
    using Birkaut.Settings;
    using Birkaut.Enums;
    using Birkaut.Game;
    using Birkaut.UI;
    using Birkaut.Player;

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        private State? state;
        public State CurrentState => (State)state;
        private State? previousState;
        private LoadSceneParameters lsp;
        //Scene scene;
        private PlayerManager pm = PlayerManager.Instance;

        public bool isPaused = false;

        // Game
        public int Tries { get; set; }  // aka lives

        public Dictionary<int, Campaign> cps = new();

        private int score = 0;
        private int currentCpId = -1;
        private int currentLevelId = -1;
        private Campaign currentCp;
        private Level currentLevel;
        public Level CurrentLevel { get => currentLevel; }
        public Campaign CurrentCp { get => currentCp; }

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
            // Init magic values
            EffectData.EffectDefaults();
            SettingsHandler.GetPrefs();

            // Load campaigns => moved to campaignpicker
            LoadCampaigns();

            // Load custom levels (maybe only in EditorCamp)


            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            //lsp = new LoadSceneParameters(LoadSceneMode.Additive);
            lsp = new LoadSceneParameters(LoadSceneMode.Single);

            state = null;
            //BeginState(State.Splash); // Splashscreen is first scene
            BeginState(State.Menu); // Directly to menu for testing
            //BeginState(State.InGame); // Directly to ingame for testing
            //BeginState(State.Editor); // Directly to editor for testing
            //BeginState(State.EditorCamp); // Directly to editorCamp for testing
            //BeginState(State.GameOver); // Directly to GameOver for testing
        }
        string SceneName(State? state)
        {
            return state switch
            {
                State.Splash => "Splash_2",
                State.Controls => "Controls_1",
                State.Menu => "Menu_1",
                State.CpPicker => "CpPicker_1",
                State.Editor => "Editor_1",
                State.EditorCamp => "EditorCamp_1",
                State.InGame => "InGame_1",
                State.GameOver => "GameOver_1",
                State.Highscores => "HighScores_1",
                State.PostLevel => "PostLevel_1",
                State.Credits => "Credits_1",
                State.Settings => "Settings_1",
                _ => string.Empty,
            };
        }
        private void OnSceneLoaded(Scene s, LoadSceneMode mode)
        {
            //Debug.Log("OnSceneLoaded:" + s.name + " mode:" + mode);
            SceneManager.SetActiveScene(s);
            GameObject.Find("/Main Camera").GetComponent<Camera>().backgroundColor = Magic.bgColor;

            switch (state)
            {
                case State.Splash:
                    Camera.main.orthographicSize = 12;
                    WallHandler.SetWalls(GameObject.Find("/Walls"), Magic.wallThickness, false);
                    GameObject.Find("/Splash").GetComponent<SplashHandler>().RunIntro();
                    pm.SetActionMap("UI");
                    break;
                case State.Menu:
                    pm.SetActionMap("UI");
                    break;
                case State.CpPicker:
                    break;
                case State.Controls:
                    break;
                case State.Help:
                    break;
                case State.Settings:
                    break;
                case State.Editor:
                    pm.SetActionMap("Editor");
                    Camera.main.orthographicSize = Magic.boardSize;
                    WallHandler.SetWalls(GameObject.Find("/Walls"), Magic.wallThickness, Magic.squarePlayArea);
                    break;
                case State.EditorCamp:
                    Camera.main.orthographicSize = 12;
                    break;
                case State.InGame:
                    Camera.main.orthographicSize = Magic.boardSize;
                    WallHandler.SetWalls(GameObject.Find("/Walls"), Magic.wallThickness, Magic.squarePlayArea);
                    _ = GameObject.Find("/Board").GetComponent<BoardHandler>().LoadLevel();
                    break;
                case State.PostLevel:
                    pm.SetActionMap("UI");
                    break;
                case State.GameOver:
                    pm.SetActionMap("UI");
                    break;
                case State.Highscores:
                    break;
                case State.Credits:
                    break;
                default:
                    break;
            }
        }

        public void PauseGame(bool paused)
        {
            isPaused = paused;
            if (paused) Time.timeScale = 0; else Time.timeScale = 1;    
        }

        public bool LoadCampaigns()
        {
            // Load campaigns
            Campaign c = Campaign.Cp1();
            if (cps.TryAdd(c.id, c) == false) return false;
            c = Campaign.Cp2();
            if (cps.TryAdd(c.id, c) == false) return false;
            c = Campaign.Cp3();
            if (cps.TryAdd(c.id, c) == false) return false;
            return true;
        }

        public bool NextCampaignLevel
        {
            get
            {
                (bool ok, Level l) = currentCp.NextLevel();
                if (ok)
                {
                    currentLevel = l;
                    currentLevelId = l.LevelId;
                    return true;
                }
                else return false;
            }
        }
 
        public bool SetLevel(int index)
        {
            if (currentCp != null)
            {
                Debug.Log("Set level " + index + " in cp " + currentCp.id + " cp levelcount: " + currentCp.levels.Count + " cp autolevelcount: " + currentCp.autoLevels.Count);
                if (currentCp.levels.TryGetValue(index, out Level l))
                {
                    currentLevel = l;
                    return true;
                }
                else return false;
            }
            else return false;
        }
        public bool SetNextLevel()
        {
            if (currentCp != null)
            {
                Debug.Log("Set next level " + (currentCp.CurrentLevelId+1) + " in cp " + currentCp.id + " cp levelcount: " + currentCp.levels.Count + " cp autolevelcount: " + currentCp.autoLevels.Count);
                (bool result, Level l) = currentCp.NextLevel();
                if (result)
                {
                    currentLevel = l;
                    return true;
                }
                else return false;
            }
            else return false;
        }
        public bool SetCp(int index)
        {
                if (cps.TryGetValue(index, out Campaign c))
                {
                    currentCp = c;
                    return true;
                }
                else return false;
        }

        public int CurrentScore { get => currentCp.CurrentScore; }


        // Options
        public bool MusicOn { get; set; }
        //public bool StarfieldOn { get; set; }


        

        public void UpdateScore(int points)
        {
            if (currentCp != null)
            {
                currentCp.AddToScore(points);
            }
            else
                this.score += points;
        }


       

        void OnSceneUnloaded(Scene s)
        {
            //Debug.Log("OnSceneUnloaded:" + s.name);
            Resources.UnloadUnusedAssets();
        }

        

        public void SwitchState(State newState, float delay)
        {
            //Debug.Log("Switchstate called, newstate:" + newState.ToString() + " delay:" + delay.ToString()); 
            if (delay > 0)
                StartCoroutine(DelayedSwitchState(newState, delay));
            else
                BeginState(newState);
        }

        IEnumerator DelayedSwitchState(State newState, float delay)
        {
            yield return new WaitForSeconds(delay);
            BeginState(newState);
            //if (previousState != null)
            //    EndState();
        }

        void BeginState(State newState)
        {
            string previousStateLog = state == null ? "null" : state.ToString();
            Debug.Log("BeginState prev:" + previousStateLog + " new:" + newState.ToString());

            if (state != null)
                previousState = state;
            state = newState;
            string s = SceneName(newState);
            //Debug.Log("Load scene: " + s);
            if (s != string.Empty)
                SceneManager.LoadScene(s, lsp);

            //Cursor.visible = (newState == State.InGame) ? false : true; // Hide cursor ingame
        }

        void EndState()
        {
            string s = SceneName(previousState);
            Debug.Log("Unload scene: " + s);
            SceneManager.UnloadSceneAsync(s);

        }

        //void Update()
        //{
        //    string s = SceneName(state); 
        //    // Update something
        //}

        public bool Drain(int newScore)
        {
            this.score = newScore;
            Tries -= 1;
            Debug.Log("Drained, tries remaining: " + Tries);
            if (Tries < 1)  // Is game over?
            {
                Debug.Log("Game over, switch state");
                SwitchState(State.GameOver, 1.5f);
                return false;
            }
            else
            {
                Debug.Log("(GM) Game not over, returning true");
                return true; // Game is not over

            }
        }

       

        private void Cleanup()
        {
            state = null;
            currentCp = null;
            currentLevel = null;
        }
        private void OnDestroy()
        {
            Cleanup();
        }
        private void OnApplicationQuit()
        {
            Cleanup();
        }
    }
}