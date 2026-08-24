namespace Birkaut.UI
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using Birkaut.Core;
    using Birkaut.Data;
    using Birkaut.MagicNumbers;
    using Birkaut.Player;
    using Birkaut.Enums;
    using UnityEngine.InputSystem;

    public class GameOverHandler : MonoBehaviour
    {
        public GameObject initialsPF;
        public TMP_Text gameOverText;
        private TMP_Text totalScoreText;
        public Button againButton;
        public Button exitButton;
        public GameObject selectThisFirst;
        private PlayerManager pm = PlayerManager.Instance;

        private void Awake()
        {
            gameOverText = GameObject.Find("/Canvas/Text/GameOver").GetComponent<TMP_Text>();
            totalScoreText = GameObject.Find("/Canvas/Text/TotalScore").GetComponent<TMP_Text>();
            againButton = GameObject.Find("/Canvas/Button/Again").GetComponent<Button>();
            exitButton = GameObject.Find("/Canvas/Button/Exit").GetComponent<Button>();
            Lib.Util.ButtonColor("Canvas");

            againButton.onClick.AddListener(Again);
            exitButton.onClick.AddListener(Exit);
            selectThisFirst = againButton.gameObject;

        }
        void Start()
        {
            //StarfieldHandler.Instance.StarfieldOn(false);
            //int score = GameManager.Instance.CurrentScore;
            //Highscores hs = GameManager.Instance.CurrentCp.hs;
            //totalScoreText.text = score.ToString();

            //// Compare this score to previous highscores
            //if (hs.Scores.FindLastIndex(x => x.score >= score) < Magic.lowestPlacementForInitials)
            //{
            pm.SetActionMap("Initials");
            GameObject initialsParent = GameObject.Find("/Canvas/Initials");
            foreach (PlayerInput player in pm.players)
            {
                Vector2 pos = Vector2.zero;
                Quaternion rot = Quaternion.identity;
                GameObject newInitials = Instantiate(initialsPF, pos, rot, initialsParent.transform);
                newInitials.GetComponent<InitialsHandler>().SetPlayer(player.GetComponent<BaPlayer>());
                newInitials.GetComponent<InitialsHandler>().SetIndexes();

            }
            //    // Instatiate initials-enter-thing for each of active players
            //}

        }

        void Update()
        {

        }

        void Again()
        {
            GameManager.Instance.Tries = (int)Magic.tries;
            GameManager.Instance.SwitchState(State.InGame, 0);
        }

        void Exit()
        {
            GameManager.Instance.SwitchState(State.Menu, 0);

        }
    }
}