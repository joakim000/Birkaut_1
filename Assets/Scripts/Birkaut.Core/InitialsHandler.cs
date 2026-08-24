namespace Birkaut.UI
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using Birkaut.Player;
    using Birkaut.Sound;
    using UnityEngine.InputSystem.UI;

    public class InitialsHandler : MonoBehaviour
    {
        // Inputs
        public TMP_Text initial1;
        public Button initial1Up;
        public Button initial1Down;
        public TMP_Text initial2;
        public Button initial2Up;
        public Button initial2Down;
        public TMP_Text initial3;
        public Button initial3Up;
        public Button initial3Down;

        public GameObject selectThisFirst;

        string[] symbols = {" ", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O",
         "P", "Q", "R", "S", "T", "U", "V", "X", "Y", "Z", "Ä", "Ä", "Ö",
            ".", "-", "_", "*", "&"};

        private int initial1Index = 0;
        private int initial2Index = 0;
        private int initial3Index = 0;

        private BaPlayer player;
        private int activeInitial = 0;
        private SoundManager sm = SoundManager.Instance;
        private AudioSource sfx;


        private void Awake()
        {
            //initial1 = transform.Find("Inital1").GetComponent<TMP_Text>();
            //initial1 = transform.Find("Inital2").GetComponent<TMP_Text>();
            //initial1 = transform.Find("Inital3").GetComponent<TMP_Text>();
            //initial1Up = transform.Find("Initial1Up").GetComponent<Button>();
            //initial1Down = transform.Find("Initial1Down").GetComponent<Button>();
            //initial2Up = transform.Find("Initial2Up").GetComponent<Button>();
            //initial2Down = transform.Find("Initial2Down").GetComponent<Button>();
            //initial3Up = transform.Find("Initial3Up").GetComponent<Button>();
            //initial3Down = transform.Find("Initial3Down").GetComponent<Button>();

            initial1Up.onClick.AddListener(Initial1UpClicked);
            initial1Down.onClick.AddListener(Initial1DownClicked);
            initial2Up.onClick.AddListener(Initial2UpClicked);
            initial2Down.onClick.AddListener(Initial2DownClicked);
            initial3Up.onClick.AddListener(Initial3UpClicked);
            initial3Down.onClick.AddListener(Initial3DownClicked);
            sfx = GetComponent<AudioSource>();

        }
        void Start()
        {
            initial1.text = "M";
            initial2.text = "L";
            initial3.text = "I";


            SetIndexes();
        }

        void Update()
        {

        }

        internal void SetPlayer(BaPlayer player)
        {
            gameObject.name = "Initials" + player.pi.playerIndex;
            initial1.text = player.initials.Substring(0, 1);
            initial2.text = player.initials.Substring(1, 1);
            initial3.text = player.initials.Substring(2, 1);
            player.GetComponentInChildren<MultiplayerEventSystem>().playerRoot = gameObject;
        }
        internal void SetIndexes()
        {
            for (int i = 0; i < symbols.Length; i++)
            {
                if (initial1.text.Equals(symbols[i])) initial1Index = i;
                if (initial2.text.Equals(symbols[i])) initial2Index = i;
                if (initial3.text.Equals(symbols[i])) initial3Index = i;
            }
        }

        private void Initial1UpClicked()
        {
            initial1Index = initial1Index + 1 >= symbols.Length ? 0 : initial1Index + 1;
            initial1.text = symbols[initial1Index];
        }
        private void Initial1DownClicked()
        {
            initial1Index = initial1Index - 1 <= 0 ? symbols.Length - 1 : initial1Index - 1;
            initial1.text = symbols[initial1Index];
        }
        private void Initial2UpClicked()
        {
            initial2Index = initial2Index + 1 >= symbols.Length ? 0 : initial2Index + 1;
            initial2.text = symbols[initial2Index];
        }
        private void Initial2DownClicked()
        {
            initial2Index = initial2Index - 1 <= 0 ? symbols.Length - 1 : initial2Index - 1;
            initial2.text = symbols[initial2Index];
        }
        private void Initial3UpClicked()
        {
            initial3Index = initial3Index + 1 >= symbols.Length ? 0 : initial3Index + 1;
            initial3.text = symbols[initial3Index];
        }
        private void Initial3DownClicked()
        {
            initial3Index = initial3Index - 1 <= 0 ? symbols.Length - 1 : initial3Index - 1;
            initial3.text = symbols[initial3Index];
        }
       
        private void ConfirmInput() 
        {
            player.initials = initial1.text + initial2.text + initial3.text;
        }

        private void CancelInput() { }


    }
}