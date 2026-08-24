namespace Birkaut.UI
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using System.Collections;
    using Birkaut.Core;
    using Birkaut.Enums;

    public class CreditsHandler : MonoBehaviour
    {
        // Inputs
        [System.NonSerialized]
        private TMP_Text creditsText;
        private Button exitButton;
        public GameObject selectThisFirst;

        private void Awake()
        {
            creditsText = GameObject.Find("/Canvas/Text/Credits").GetComponent<TMP_Text>();
            exitButton = GameObject.Find("/Canvas/Button/Exit").GetComponent<Button>();
            creditsText.alpha = 0f;
            exitButton.onClick.AddListener(Exit);
            Lib.Util.ButtonColor("Canvas");
            selectThisFirst = exitButton.gameObject;

        }

        private void Start()
        {
            _ = StartCoroutine(Lib.Util.AlphaFadeIn(creditsText, 0.005f));
        }

        private void Exit()
        {
            GameManager.Instance.SwitchState(State.Menu, 0);
        }

    }
}