namespace Birkaut.UI
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using Birkaut.MagicNumbers;
    using Birkaut.Core;
    using Birkaut.Enums;
    using Birkaut.Sound;

    public class MenuHandler : MonoBehaviour
    {
        private GameManager gm = GameManager.Instance;
        private SoundManager sm = SoundManager.Instance;

        TMP_Text title;
        Button play1Button;
        //Button play2Button;
        Button editorCampButton;
        Button editorButton;
        Button highscoreButton;
        Button creditsButton;
        Button settingsButton;
        Toggle starfieldToggle;
        Toggle musicToggle;
        Toggle testToggle;

        public GameObject selectThisFirst;
        

        private void Awake()
        {
            
            title = GameObject.Find("/Canvas/Text/Title").GetComponent<TMP_Text>();
            play1Button = GameObject.Find("/Canvas/Button/Play1").GetComponent<Button>();
            //play2Button = GameObject.Find("/Canvas/Button/Play2").GetComponent<Button>();
            editorCampButton = GameObject.Find("/Canvas/Button/EditCamp").GetComponent<Button>();
            editorButton = GameObject.Find("/Canvas/Button/Edit").GetComponent<Button>();
            settingsButton = GameObject.Find("/Canvas/Toggle/Settings").GetComponent<Button>();
            highscoreButton = GameObject.Find("/Canvas/Button/Highscore").GetComponent<Button>();
            creditsButton = GameObject.Find("/Canvas/Button/Credits").GetComponent<Button>();
            starfieldToggle = GameObject.Find("/Canvas/Toggle/Starfield").GetComponent<Toggle>();
            musicToggle = GameObject.Find("/Canvas/Toggle/Music").GetComponent<Toggle>();
            testToggle = GameObject.Find("/Canvas/Toggle/Test").GetComponent<Toggle>();
            selectThisFirst = play1Button.gameObject;
        }


        void Start()
        {
            Lib.Util.ButtonColor("Canvas");

            play1Button.onClick.AddListener(Play1);
            //play2Button.onClick.AddListener(Play2);
            editorCampButton.onClick.AddListener(EditorCamp);
            editorButton.onClick.AddListener(Editor);
            highscoreButton.onClick.AddListener(HighScores);
            creditsButton.onClick.AddListener(Credits);
            settingsButton.onClick.AddListener(Settings);

            starfieldToggle.onValueChanged.AddListener(delegate
            {
                Toggles(starfieldToggle);
            });
            musicToggle.onValueChanged.AddListener(delegate
            {
                Toggles(musicToggle);
            });
            testToggle.onValueChanged.AddListener(delegate
            {
                Toggles(testToggle);
            });

            starfieldToggle.isOn = PlayerPrefs.GetInt("Starfield") == 1;
            musicToggle.isOn = PlayerPrefs.GetInt("Music") == 1;
            testToggle.isOn = Magic.testing;

            StarfieldHandler.Instance.StarfieldOn(PlayerPrefs.GetInt("Starfield") == 1);

            //List<MultiplayerEventSystem> mseList = new();
            //for (int i = 0; i <=3; i++)
            //{
            //    GameObject p = GameObject.FindGameObjectWithTag("Player" + i);
            //    if (p != null)
            //    {
            //       mseList.Add(p.GetComponentInChildren<MultiplayerEventSystem>());
            //    }
            //}
            //foreach (MultiplayerEventSystem m in mseList)
            //{
            //    m.playerRoot = GameObject.Find("/Canvas");
            //    m.firstSelectedGameObject = play1Button.gameObject;
            //}
        }

        void Update()
        {

        }
        void Settings()
        { gm.SwitchState(State.Settings, 0f); }

        void Play1()
        {
             gm.SwitchState(State.CpPicker, 0f); 

            //gm.Tries = (int)Magic.tries;
            //bool setCpResult = gm.SetCp(1);
            //bool setLevelResult = gm.SetNextLevel();
            //Debug.Log("setCpResult:" + setCpResult + " setLevelResult:" + setLevelResult);
            //if (setCpResult && setLevelResult)
            //    gm.SwitchState(State.InGame, 0f);
        }
        void EditorCamp()
        { gm.SwitchState(State.EditorCamp, 0f); }
        void Editor()
        { gm.SwitchState(State.Editor, 0f); }
        void HighScores()
        { gm.SwitchState(State.Splash, 0f); }
        void Credits()
        { gm.SwitchState(State.Credits, 0f); }
        public void Toggles(Toggle t)
        {
            switch (t.name)
            {
                case "Music":
                    gm.MusicOn = t.isOn;
                    //MusicHandler.Instance.MusicdOn(t.isOn);
                    SetTogglePref("Music", t.isOn);
                    break;
                case "Starfield":
                    //gm.StarfieldOn = t.isOn;
                    StarfieldHandler.Instance.StarfieldOn(t.isOn);
                    SetTogglePref("Starfield", t.isOn);
                    break;
                case "Test":
                    Magic.testing = t.isOn;
                    break;
            }
        }

        void SetTogglePref(string key, bool on)
        {
            if (on)
                PlayerPrefs.SetInt(key, 1);
            else
                PlayerPrefs.SetInt(key, 0);
            PlayerPrefs.Save();
        }
    }
}