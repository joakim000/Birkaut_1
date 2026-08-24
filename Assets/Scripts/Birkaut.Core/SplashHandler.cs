namespace Birkaut.UI
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using System.Collections;
    using Birkaut.Core;
    using Birkaut.MagicNumbers;
    using Birkaut.Data;
    using Birkaut.Game;
    using Birkaut.Enums;
    using Birkaut.Lib;

    public class SplashHandler : MonoBehaviour
    {
        TMP_Text intro1;
        TMP_Text intro2;
        Button startButton;
        TMP_Text startButtonText;
        BoardHandler splashBoard;
        public GameObject selectThisFirst;


        public TMP_Text title;
        public TMP_Text hsHeader;


        public ScrollRect hsScroll;
        public TMP_Text hsText;
        Coroutine scrollRoutine;

        private void Awake()
        {
            title = GameObject.Find("/SplashCanvas/Text/Title").GetComponent<TMP_Text>();
            intro1 = GameObject.Find("/SplashCanvas/Text/IntroText1").GetComponent<TMP_Text>();
            intro2 = GameObject.Find("/SplashCanvas/Text/IntroText2").GetComponent<TMP_Text>();
            startButton = GameObject.Find("/SplashCanvas/Button/Start").GetComponent<Button>();
            startButtonText = GameObject.Find("/SplashCanvas/Button/Start/StartButtonText").GetComponent<TMP_Text>();
            selectThisFirst = startButton.gameObject;
           
        }


        void Start()
        {
            startButton.onClick.AddListener(StartAction);
            //StarfieldHandler.Instance.StarfieldOn(false);
            splashBoard = GameObject.Find("/Board").GetComponent<BoardHandler>();
            splashBoard.ScoreTMP.SetActive(false);
        }

        public void RunIntro()
        {
            intro1.alpha = intro2.alpha = startButtonText.alpha = 0;
            SetHighScoreText(hsText.text);
            _ = StartCoroutine(TextFade());
        }

        float dilateIncrement = 0.001f;
        float dilateCurrent = 0;
        void Update()
        {
            dilateCurrent = dilateCurrent + dilateIncrement > 1 ? 0 : dilateCurrent += dilateIncrement;
            startButtonText.materialForRendering.SetFloat("_UnderlayDilate", dilateCurve.Evaluate(dilateCurrent));
        }

        private void StartAction()
        {
            Debug.Log("Splashhandler startAction");
            GameManager.Instance.SwitchState(State.Menu, 0f);
        }

        private void SetHighScoreText(string txt)
        {
            string seventeenNewline = "\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n";
            string newTxt = seventeenNewline + txt;
            float heightPerLine = 27.575f;
            int lineCount = txt.CountOccurences("\n");
            float newHeight = (lineCount * heightPerLine) + (17 + 17) * heightPerLine; // 17 roweqivalents before and after
            hsText.rectTransform.SetHeight(newHeight);
            hsText.text = newTxt;
        }
        
        private void LaunchBall()
        {
            Vector2 pos = Vector2.zero;
            Vector2 velo = Vector2.up * Magic.launchImpulse;
            var newBall = splashBoard.CreateBall(pos);
            newBall.doFollowBat = false;
            newBall.GetComponent<Rigidbody2D>().linearVelocity = velo;
        }

        private IEnumerator TextFade()
        {
            yield return new WaitForSeconds(1f);
            _ = StartCoroutine(Util.AlphaFadeInOut(intro1));
            yield return new WaitForSeconds(2f);
            _ = StartCoroutine(Util.AlphaFadeInOut(intro2));
            yield return new WaitForSeconds(2f);
            splashBoard.LoadLevel(new Level(logoLevel), 0.0025f);
            yield return new WaitForSeconds(1.8f);
            LaunchBall();
        }
       
        public void BlocksClear()
        {
            _ = StartCoroutine(Util.AlphaFadeIn(title, 0.0007f));
            _ = StartCoroutine(Util.AlphaFadeIn(hsHeader, 0.0004f));
            _ = StartCoroutine(Util.AlphaFadeIn(startButtonText, 0.0002f));
            //dilateRoutine = StartCoroutine(DilateFade(startButtonText));
            scrollRoutine = StartCoroutine(ScrollScrollRect(hsScroll, 0.00005f));

        }

        public AnimationCurve dilateCurve;
        private Coroutine dilateRoutine;
        IEnumerator DilateFade(TMP_Text text)
        {
            float increment = 0.001f;
            Material mat = startButtonText.materialForRendering;
            float x = 0;
            while (true)
            {
                mat.SetFloat("_UnderlayDilate", dilateCurve.Evaluate(x));
                x = x + increment > 1 ? 0 : x += increment;
                yield return null;
            }
        }

        private IEnumerator ScrollScrollRect(ScrollRect s, float normalizedAmountPerFrame)
        {
            Debug.Log("Splash intro start scroll");
            while (true)
            {
                s.verticalNormalizedPosition = 1;
                while (s.verticalNormalizedPosition > normalizedAmountPerFrame)
                {
                    s.verticalNormalizedPosition -= normalizedAmountPerFrame;
                    yield return null;
                }
            }
        }

        private void OnDestroy()
        {
            if (dilateRoutine != null) StopCoroutine(dilateRoutine);
            if (scrollRoutine != null) StopCoroutine(scrollRoutine);
        }

        //string logoLevel = "2:Birkaut 2:11:45:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:X::::Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:Normal:RGBA(0.863, 0.192, 0.196):2:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X:::";
        private readonly string logoLevel = "2:Birkaut 2:11:45:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::Multiball:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:X::::Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:Normal:RGBA(0.863, 0.192, 0.196):1:100:Bigball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:Multiball:RGBA(0.863, 0.192, 0.196):1:100:X::::X::::X::::X:::";
    }
}