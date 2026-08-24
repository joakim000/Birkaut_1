namespace Birkaut.Player
{

    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using UnityEngine.InputSystem;
    using UnityEngine.SceneManagement;
    using UnityEngine.InputSystem.UI;

    public class PlayerManager : MonoBehaviour
    {
        public static PlayerManager Instance;
        public List<PlayerInput> players = new(4);

        public const string mapUi = "UI";
        public const string mapGame = "Game";
        public const string mapEditor = "Editor";
        public const string mapInitials = "Initials";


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
        //void Start()
        //{ }
        //void Update()
        //{ }

        public void OnPlayerJoined(PlayerInput player)
        {
            var scene = SceneManager.GetActiveScene();
            //Debug.Log("playerjoined, activescene:" + scene.name);
            if (player.playerIndex > 3)
            {
                Debug.Log("playerIndex out of range");
            }
            else
            {
                players.Add(player);
                player.tag = "Player" + player.playerIndex;
                player.name = "Player" + player.playerIndex;
                BaPlayer handler = player.GetComponent<BaPlayer>();
                //SceneManager.MoveGameObjectToScene(player.GetComponent<BaPlayer>().gameObject, SceneManager.GetSceneByName("Main"));

                handler.pi = player.GetComponent<PlayerInput>();
                handler.mse = player.GetComponentInChildren<MultiplayerEventSystem>();
                handler.im = player.GetComponentInChildren<InputSystemUIInputModule>();
                handler.pi.uiInputModule = handler.im;

                PlayerInput pi = player.GetComponent<PlayerInput>();
                switch (handler.controlType)
                {
                    case Enums.ControlType.Mouse:
                        pi.defaultControlScheme = "Mouse";
                        break;
                    case Enums.ControlType.Gamepad:
                        pi.defaultControlScheme = "Gamepad";
                        break;
                    case Enums.ControlType.Keyboard1:
                        pi.defaultControlScheme = "Keyboard1";
                        break;
                    case Enums.ControlType.Keyboard2:
                        pi.defaultControlScheme = "Keyboard2";
                        break;
                    default:
                        break;
                }
                // Add player to bat if already ingame
                GameObject bat = GameObject.FindGameObjectWithTag("Bat" + player.playerIndex);
                if (bat != null)
                    player.GetComponent<BaPlayer>().SetBat(bat);

                Debug.Log("Player joined, index:" + player.playerIndex + " playertag:" + player.tag);
            }
        }

        void OnPlayerLeft(PlayerInput playerInput)
        {
            Debug.Log("A player left the game.");
        }

        public void SetActionMap(string mapName)
        {
            foreach (PlayerInput pi in players)
            {
                pi.currentActionMap = pi.actions.FindActionMap(mapName);
                Debug.Log("Player " + pi.playerIndex + " currentActionMap: " + pi.currentActionMap.ToString());
            }
           
        }
    }
}