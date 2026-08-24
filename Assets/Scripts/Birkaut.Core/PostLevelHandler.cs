namespace Birkaut.UI
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using Birkaut.Core;
    using Birkaut.Enums;


    public class PostLevelHandler : MonoBehaviour
    {

        // Inputs
        [System.NonSerialized]
        private TMP_Text levelClearText;
        private TMP_Text cpClearText;
        private TMP_Text totalScoreText;
        //private TMP_InputField aField;
        private Button nextButton;
        private Button exitButton;
        public GameObject selectThisFirst;


        private void Awake()
        {
            levelClearText = GameObject.Find("/Canvas/Text/LevelClear").GetComponent<TMP_Text>();
            cpClearText = GameObject.Find("/Canvas/Text/CpClear").GetComponent<TMP_Text>();
            totalScoreText = GameObject.Find("/Canvas/Text/TotalScore").GetComponent<TMP_Text>();
            //aField = GameObject.Find("/Canvas/Field/Ex").GetComponent<TMP_InputField>();
            nextButton = GameObject.Find("/Canvas/Button/Next").GetComponent<Button>();
            exitButton = GameObject.Find("/Canvas/Button/Exit").GetComponent<Button>();

            nextButton.onClick.AddListener(Next);
            exitButton.onClick.AddListener(Exit);
            nextButton.interactable = false;
            levelClearText.enabled = false;
            cpClearText.enabled = false;
            Lib.Util.ButtonColor("Canvas");
            selectThisFirst = nextButton.gameObject;
        }
        void Start()
        {
            StarfieldHandler.Instance.StarfieldOn(false);
            totalScoreText.text = GameManager.Instance.CurrentScore.ToString();
            bool nextExists = GameManager.Instance.NextCampaignLevel;
            if (nextExists)
            {
                levelClearText.enabled = true;
                nextButton.interactable = true;
            }
            else // Campaign clear
            {
                cpClearText.enabled = true;
            }

        }

        void Update()
        {
        }

        private void Next()
        {
            Debug.Log("PostLevel nextbtn");
            //GameManager.Instance.SetNextLevel();
            GameManager.Instance.SwitchState(State.InGame, 0);
        }

        private void Exit()
        {
            GameManager.Instance.SwitchState(State.Menu, 0);
        }
    }
}