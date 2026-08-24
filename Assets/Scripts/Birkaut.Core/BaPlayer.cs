namespace Birkaut.Player
{
    using UnityEngine;
    using UnityEngine.InputSystem;
    using Birkaut.Enums;
    using Birkaut.Game;
    using Birkaut.MagicNumbers;
    using Birkaut.Core;
    using UnityEngine.InputSystem.UI;
    using Birkaut.UI;
    using Birkaut.Edit;
    using Birkaut.Settings;

    public class BaPlayer : MonoBehaviour
    {
        //public int playerIndex;
        //public GameObject bat;
        public BatHandler bat = null;
        public string initials = "   ";
        public ControlType controlType = ControlType.Gamepad; // Default
        private GameManager gm = GameManager.Instance;

        internal MultiplayerEventSystem mse;
        internal PlayerInput pi;
        internal InputSystemUIInputModule im;

        // Collectables
        public int Score { get; set; }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            //pi = GetComponent<PlayerInput>();
            //mse = GetComponentInChildren<MultiplayerEventSystem>();
            //im = GetComponentInChildren<InputSystemUIInputModule>();
            //pi.uiInputModule = im;
        }
        //private void Start() { }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, 1);
        }

        public void SetBat(GameObject b)
        {
            Debug.Log("SetBat on human player:  tag " + b.tag + " controltype " + controlType.ToString());
            bat = b.GetComponent<BatHandler>();
            bat.GetComponent<Renderer>().enabled = true;
            //bat.GetComponent<CapsuleCollider2D>().enabled = true;
            bat.GetComponent<PolygonCollider2D>().enabled = true;
            bat.player = this;
            //if (GameManager.Instance.CurrentState == State.InGame)
            if (true)
            {
                bat.WallOn(Magic.cheaterWalls);
                bat.InputsActive = true;
            }
            if (pi == null) Debug.Log("pi is null");
            if (pi.currentActionMap == null) Debug.Log("pi.currentActionMap is null");
            if (pi.actions == null) Debug.Log("pi.actions is null");
            if (pi.actions.FindActionMap("Game") == null) Debug.Log("pi.actions.FindActionMap(Game) is null");

            pi.currentActionMap = pi.actions.FindActionMap("Game");
            Debug.Log("Player " + pi.playerIndex + " currentactionmap: " + pi.currentActionMap.ToString());
            //var scheme = GetComponent<PlayerInput>().uiInputModule.
        }

        public void OnLaunch(InputAction.CallbackContext context)
        {
            if (bat != null && context.action.triggered)
                bat.LaunchBall();
        }
        public void OnCannon(InputAction.CallbackContext context)
        {
            if (bat != null && context.action.triggered)
                bat.FireCannon();
        }
        public void OnRotate(InputAction.CallbackContext context)
        {
            if (bat != null && context.action.triggered)
                bat.RotateInput = context.ReadValue<float>();
        }
        public void OnJoin(InputAction.CallbackContext context)
        {
            var path = context.control.path;
            //var device = context.control.device;
            //var displayName = context.control.displayName;
            //Debug.Log("Joinaction: controlpath: |" + path + "|" + displayName + "|" + device.name + "|" + device.description + "|" + device.deviceId + "|" + context.action.phase);
            if (path.Contains("Mouse"))
                controlType = ControlType.Mouse;
            else if (path.Contains("Controller"))
                controlType = ControlType.Gamepad;
            if (path.Contains("Keyboard"))
                controlType = ControlType.Keyboard1;
            //Debug.Log("Joinaction: controlpath: |" + path + "| controlType set to:" + controlType);
            if (gm.CurrentState.Equals(State.Splash))
            {
                Debug.Log("OnJoin switch state to menu");
                gm.SwitchState(State.Menu, 0.05f);
            }
        }

        private bool IsMouse(InputAction.CallbackContext context)
        {
            return context.control.path.Contains("Mouse");
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            //Debug.Log("OnMove " + " triggered:" + context.action.triggered + " phase: " + context.action.phase +" controltype:" + controlType + " noeqMouse:" + !controlType.Equals(ControlType.Mouse) + " Physmouse:" + Magic.physicsMouse + " Value:" + context.ReadValue<Vector2>());
            if (bat != null && (context.action.phase == InputActionPhase.Performed || context.action.phase == InputActionPhase.Canceled) && (Magic.physicsMouse || (!IsMouse(context))))
            {
                bat.PhysicsMove(context.ReadValue<Vector2>());
            }
        }
        public void OnPosition(InputAction.CallbackContext context)
        {
            if (bat != null && context.action.triggered && (IsMouse(context) && !Magic.physicsMouse))
            {
                //Debug.Log("OnPosition " + "hasBat:" + hasBat + " triggered:" + context.action.triggered + " controltype:" + controlType + " eqMouse:" + controlType.Equals(ControlType.Mouse) + " Nophysmouse:" + !Magic.physicsMouse + " Value:" + context.ReadValue<Vector2>());
                bat.PositionMove(context.ReadValue<Vector2>());
            }
        }

        public void OnTest(InputAction.CallbackContext context)
        {
            var path = context.control.path;
            Debug.Log("OnTest " + path);
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            var path = context.control.path;
            Debug.Log("OnPause " + path);
            gm.PauseGame(!gm.isPaused);
            if (bat != null)
                bat.board.PauseMenu(gm.isPaused);
        }

        public void OnNavigate(InputAction.CallbackContext context)
        {
            if (mse == null) Debug.Log("MSE is null!");
            else
            if (mse.currentSelectedGameObject == null)
            {
                switch (GameManager.Instance.CurrentState)
                {
                    case State.Splash:
                        mse.SetSelectedGameObject(GameObject.Find("/Splash").GetComponent<SplashHandler>().selectThisFirst);
                        break;
                    case State.Menu:
                        mse.SetSelectedGameObject(GameObject.Find("/Menu").GetComponent<MenuHandler>().selectThisFirst);
                        break;
                    case State.Controls:
                        break;
                    case State.Help:
                        break;
                    case State.Settings:
                        mse.SetSelectedGameObject(GameObject.Find("/Settings").GetComponent<SettingsHandler>().selectThisFirst);
                        break;
                    case State.Editor:
                        mse.SetSelectedGameObject(GameObject.Find("/EditCanvas").GetComponent<EditCanvasHandler>().selectThisFirst);
                        break;
                    case State.EditorCamp:
                        break;
                    case State.InGame:
                        break;
                    case State.PostLevel:
                        mse.SetSelectedGameObject(GameObject.Find("/PostLevel").GetComponent<PostLevelHandler>().selectThisFirst);
                        break;
                    case State.GameOver:
                        mse.SetSelectedGameObject(GameObject.Find("/GameOver").GetComponent<GameOverHandler>().selectThisFirst);
                        break;
                    case State.Highscores:
                        break;
                    case State.Credits:
                        mse.SetSelectedGameObject(GameObject.Find("/Credits").GetComponent<CreditsHandler>().selectThisFirst);
                        break;
                    default:
                        break;
                }
            }
        }
        //public void OnNavigate(InputAction.CallbackContext context)
        //{
        //    if (mse == null) Debug.Log("MSE is null!");
        //    else
        //    if (mse.currentSelectedGameObject == null)
        //    {
        //        GameObject canvas = GameObject.Find("/Canvas");
        //        if (canvas != null)
        //        {
        //            Button b = canvas.GetComponentInChildren<Button>();
        //            if (b != null)
        //                mse.SetSelectedGameObject(b.gameObject);
        //        }
        //    }
        //}



    }
}