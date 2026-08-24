namespace Birkaut.Game
{

    using UnityEngine;
    using System.Collections.Generic;
    using System.Collections;
    using TMPro;
    using Birkaut.Player;
    using Birkaut.MagicNumbers;
    using Birkaut.Data;
    using Birkaut.Enums;
    using Birkaut.Core;
    using Birkaut.Sound;
    //using UnityEngine.UIElements;
    using UnityEngine.UI;

    public class BoardHandler : MonoBehaviour
    {
        /// Prefabs
        public GameObject blockPF;
        public GameObject ballPF;
        public GameObject batPF;

        // Audio
        private AudioSource sfx;

        /// UI
        public GameObject ScoreTMP; // UI object for displaying score
        public TMP_Text statsBall;
        public TMP_Text statsNorth;
        public TMP_Text statsEast;
        public TMP_Text statsWest;
        public TMP_Text statsSouth;
        private EffectStats ballStats;
        public GameObject pauseCanvas;
        public GameObject selectThisFirst;
        public Button resumeButton;
        public Button exitButton;

        // Game
        private Level currentLevel;
        internal int Score { get; set; }
        private int unbreakableBlocks = 0;
        private bool levelLoaded;
        private bool levelCleared;

        /// Objects
        internal List<GameObject> Blocks { get; set; }
        internal List<GameObject> Balls { get; set; }
        private List<GameObject> Bats { get; set; }
        //public List<GameObject> Shot { get; set; }
        private GameObject blocksGo, ballsGo, batsGo;
        internal GameObject ShotGo { get; set; }

        private SoundManager sm = SoundManager.Instance;


        private void Awake()
        {
            blocksGo = GameObject.Find("/Board/Blocks");
            ballsGo = GameObject.Find("/Board/Balls");
            batsGo = GameObject.Find("/Board/Bats");
            ShotGo = GameObject.Find("/Board/Shot");
            Blocks = new List<GameObject>(200);
            Balls = new List<GameObject>(10);
            Bats = new List<GameObject>(4);
            Color[] gradient = { new Color(0, 1, 0.2457f, 0), new Color(1, 0.7541699f, 0, 0), new Color(0, 0.4669724f, 1, 0), new Color(1, 0, 0.8515973f, 0) };
            if (ScoreTMP != null)
                ScoreTMP.GetComponent<TMP_Text>().colorGradient = new VertexGradient(gradient[0], gradient[1], gradient[2], gradient[3]);
            sfx = GetComponent<AudioSource>();
           
    
        }

        private void Start()
        {
            StarfieldHandler.Instance.StarfieldOn(PlayerPrefs.GetInt("Starfield") == 1);
            if (GameManager.Instance.CurrentState == State.InGame)
            {
                InitBat(0, BatCardinal.S, false);
                InitBat(1, BatCardinal.W, false);
                InitBat(2, BatCardinal.E, false);
                InitBat(3, BatCardinal.N, false);
                for (int i = 0; i <= 3; i++)
                {
                    if (PlayerManager.Instance.players.Exists(x => x.tag == "Player" + i.ToString()))
                        PlayerManager.Instance.players.Find(x => x.tag == "Player" + i.ToString()).GetComponent<BaPlayer>().SetBat(Bats.Find(x => x.tag == "Bat" + i.ToString()));
                }
                InitBall(GameObject.FindWithTag("Bat0").GetComponent<BatHandler>());
                ballStats = new(null, statsBall);


                resumeButton.onClick.AddListener(Resume);
                exitButton.onClick.AddListener(Exit);
                pauseCanvas.SetActive(false);
            }
            if (GameManager.Instance.CurrentState == State.Splash) { }
            

            //WallOn(true, GameObject.Find("/Walls/WallN"));
            //WallOn(true, GameObject.Find("/Walls/WallS"));
            //WallOn(true, GameObject.Find("/Walls/WallE"));
            //WallOn(true, GameObject.Find("/Walls/WallW"));

            //_ = LoadLevel();
        }
       
        //void Update(){ }

        private void Resume()
        {
            GameManager.Instance.PauseGame(false);
            PauseMenu(false);
        }
        private void Exit()
        {
            GameManager.Instance.PauseGame(false);
            GameManager.Instance.SwitchState(State.Menu, 1f);
        }


        internal void PauseMenu(bool show)
        {
            Color[] showGradient = { new Color(0, 1, 0.2457f, 1), new Color(1, 0.7541699f, 0, 1), new Color(0, 0.4669724f, 1, 1), new Color(1, 0, 0.8515973f, 1) };
            Color[] hideGradient = { new Color(0, 1, 0.2457f, 0), new Color(1, 0.7541699f, 0, 0), new Color(0, 0.4669724f, 1, 0), new Color(1, 0, 0.8515973f, 0) };
            pauseCanvas.SetActive(show);
            if (show)
                ScoreTMP.GetComponent<TMP_Text>().colorGradient = new VertexGradient(showGradient[0], showGradient[1], showGradient[2], showGradient[3]);
            else
                ScoreTMP.GetComponent<TMP_Text>().colorGradient = new VertexGradient(hideGradient[0], hideGradient[1], hideGradient[2], hideGradient[3]);

        }

        private void ClearBalls()
        {
            foreach (GameObject ball in Balls)
            {
                GameObject.Destroy(ball);
            }
            Balls.Clear();
            foreach (GameObject bat in Bats)
            {
                bat.GetComponent<BatHandler>().ballsToLaunch.Clear();
            }
        }

        internal void AddOrRemoveTries(int tries)
        {
            GameManager.Instance.Tries += tries;
        }

        public bool LoadLevel(Level l)
        {
            levelLoaded = false;
            currentLevel = l;
            StartCoroutine(GenerateBlocks(currentLevel, Magic.generateDelay));
            return true;
        }
        public bool LoadLevel(Level l, float delay)
        {
            levelLoaded = false;
            currentLevel = l;
            StartCoroutine(GenerateBlocks(currentLevel, delay));
            return true;
        }
        public bool LoadLevel()
        {
            Debug.Log("Boardhandler loading level: " + GameManager.Instance.CurrentLevel.Name);
            levelLoaded = false;
            if (GameManager.Instance.CurrentLevel != null)
            {
                currentLevel = GameManager.Instance.CurrentLevel;
                StartCoroutine(GenerateBlocks(currentLevel, Magic.generateDelay));
                return true;
            }
            else
                return false;
        }


        /*** Start of initiate board functions: Blocks, bats, balls, walls ***/
        private void GenerateBlocks(Level lvl)
        {
            Debug.Log("Build level");
            Queue<Vector2> positions = LevelUtil.CalculateBlockPositions(lvl.Rows, lvl.Cols, Magic.scale);
            Queue<HexBlock> buildBlocks = new Queue<HexBlock>(lvl.Blocks);
            int nextId = 0;
            Debug.Assert(positions.Count == buildBlocks.Count, "Positions.Count " + positions.Count + "  did not match buildBlocks.Count " + buildBlocks.Count);
            while (positions.Count > 0)
            {
                HexBlock nextBlock = buildBlocks.Dequeue();
                if (nextBlock.effect == BlockEffect.X) // Void-block, skip spot
                    positions.Dequeue();
                else
                {
                    GameObject newBlock = Instantiate(blockPF, positions.Dequeue(), Quaternion.identity, blocksGo.transform);
                    Blocks.Add(newBlock);
                    BlockHandler handler = newBlock.GetComponent<BlockHandler>();
                    handler.Board = this;
                    handler.Id = nextId++;
                    handler.MaxHp = nextBlock.hp;
                    handler.ScorePoints = nextBlock.score;
                    handler.Effect = nextBlock.effect;
                    if (nextBlock.effect == BlockEffect.Unbreakable)
                        unbreakableBlocks++;
                    newBlock.GetComponent<SpriteRenderer>().color = nextBlock.color;
                }
            }
            levelLoaded = true;
        }
        private IEnumerator GenerateBlocks(Level lvl, float delay)
        {
            Debug.Log("Build level with delay " + delay);
            Queue<Vector2> positions = LevelUtil.CalculateBlockPositions(lvl.Rows, lvl.Cols, Magic.scale);
            Queue<HexBlock> buildBlocks = new Queue<HexBlock>(lvl.Blocks);
            int nextId = 0;
            Debug.Assert(positions.Count == buildBlocks.Count, "Positions.Count " + positions.Count + "did not match buildBlocks.Count" + buildBlocks.Count);
            while (positions.Count > 0)
            {
                yield return new WaitForSeconds(delay);
                HexBlock nextBlock = buildBlocks.Dequeue();
                if (nextBlock.effect == BlockEffect.X) // Void-block, skip spot
                    positions.Dequeue();
                else
                {
                    GameObject newBlock = Instantiate(blockPF, positions.Dequeue(), Quaternion.identity, blocksGo.transform);
                    Blocks.Add(newBlock);
                    BlockHandler handler = newBlock.GetComponent<BlockHandler>();
                    handler.Board = this;
                    handler.Id = nextId++;
                    newBlock.name = "HexBlock" + handler.Id;
                    handler.MaxHp = nextBlock.hp;
                    handler.ScorePoints = nextBlock.score;
                    handler.Effect = nextBlock.effect;
                    handler.SetIcon();
                    if (nextBlock.effect == BlockEffect.Unbreakable)
                        unbreakableBlocks++;
                    newBlock.GetComponent<SpriteRenderer>().color = nextBlock.color;
                }
            }
            levelLoaded = true;
        }
        private BatHandler InitBat(int index, BatCardinal bc, bool enable)
        {
            Vector2 pos = Vector2.zero; // Borde inte behövas med komplett switch?
            Quaternion rot = Quaternion.identity;
            string name = "Bat" + index;
            TMP_Text statsText = statsBall; // Needs to be assigned, will always be replaced in switch-block
            switch (bc)
            {
                case BatCardinal.S:
                    //pos = new Vector2(0, -Magic.batCardinalNS);
                    pos = GameObject.Find("/Walls/WallS").transform.position;
                    pos.y += Magic.batWallOffset;
                    //rot = Quaternion.Euler(0, 0, 90); // Capsule
                    rot = Quaternion.Euler(0, 0, 0);
                    name += "_S";
                    statsText = statsSouth;
                    break;
                case BatCardinal.N:
                    //pos = new Vector2(0, Magic.batCardinalNS);
                    pos = GameObject.Find("/Walls/WallN").transform.position;
                    pos.y -= Magic.batWallOffset;
                    //rot = Quaternion.Euler(0, 0, 270); // Capsule
                    rot = Quaternion.Euler(0, 0, 180);
                    name += "_N";
                    statsText = statsNorth;
                    break;
                case BatCardinal.W:
                    //pos = new Vector2(-Magic.batCardinalEW, 0);
                    pos = GameObject.Find("/Walls/WallW").transform.position;
                    pos.x += Magic.batWallOffset;
                    //rot = Quaternion.Euler(0, 0, 180); // Capsule
                    rot = Quaternion.Euler(0, 0, 90);
                    name += "_W";
                    statsText = statsWest;
                    break;
                case BatCardinal.E:
                    //pos = new Vector2(Magic.batCardinalEW, 0);
                    pos = GameObject.Find("/Walls/WallE").transform.position;
                    pos.x -= Magic.batWallOffset;
                    //rot = Quaternion.Euler(0, 0, 0); // Capsule
                    rot = Quaternion.Euler(0, 0, 270);
                    name += "_E";
                    statsText = statsEast;
                    break;
            }
            GameObject newBat = Instantiate(batPF, pos, rot, batsGo.transform);
            newBat.name = name;
            Bats.Add(newBat);
            newBat.tag = "Bat" + index;

            if (!enable)
            {
                newBat.GetComponent<SpriteRenderer>().enabled = false;
                //newBat.GetComponent<CapsuleCollider2D>().enabled = false;
                newBat.GetComponent<PolygonCollider2D>().enabled = false;
            }
            BatHandler handler = newBat.GetComponent<BatHandler>();
            handler.SetCardinal(bc);
            handler.board = this;
            handler.stats = new(bc, statsText); 

            // Magnet effect testing
            //if (bs == BatCardinal.S && Magic.testing) handler.MagnetPower(true);

            return handler;
        }
        private int ballId = 0;
        private GameObject InitBall(BatHandler bat)
        {
            Vector2 pos = bat.gameObject.transform.position;
            switch (bat.Cardinal)
            {
                case BatCardinal.N:
                    pos.y -= Magic.batBallOffset;
                    break;
                case BatCardinal.W:
                    pos.x += Magic.batBallOffset;
                    break;
                case BatCardinal.S:
                    pos.y += Magic.batBallOffset;
                    break;
                case BatCardinal.E:
                    pos.x -= Magic.batBallOffset;
                    break;
            }
            var newBall = CreateBall(pos);
            // Associated bat
            bat.ballsToLaunch.Enqueue(newBall.gameObject);
            newBall.followBat = bat;
            newBall.PreviousBatTag = bat.tag;

            return newBall.gameObject;
        }

        internal void WallOn(bool on, GameObject wall)
        {
            if (on)
            {
                wall.tag = "Wall";
                wall.GetComponent<SpriteRenderer>().color = Magic.wallColor;
            }
            else if (!Magic.testing)
            {
                wall.tag = "Ob";
                wall.GetComponent<SpriteRenderer>().color = Magic.obColor;
            }
        }

        /*** End of initiate board functions: Blocks, bats, balls, walls ***/

        /// Set up next try after ball drain
        internal void NextTry(BatHandler bat)
        {
            //StopAllCoroutines();
            foreach (GameObject b in Bats)
            {
                BatHandler handler = b.GetComponent<BatHandler>();
                //b.GetComponent<BatHandler>().StopAllCoroutines();
                if (handler.coroutineMultiball != null)
                    StopCoroutine(handler.coroutineMultiball);
                b.GetComponent<BatHandler>().ballsToLaunch.Clear();
            }
            InitBall(bat);
        }
        internal void BlockCounter()
        {
            //Debug.Log("(Blockcounter) Blocks remaining: " + blocks.Count + "  Score:" + score);
            //  Cleared level
            if (levelLoaded && Blocks.Count - unbreakableBlocks == 0)
            {
                ClearBalls();
                levelCleared = true;
                if (GameManager.Instance.CurrentState == State.InGame)
                {
                    Debug.Log("Level clear, score:" + Score);
                    GameManager.Instance.UpdateScore(Score);
                    GameManager.Instance.SwitchState(State.PostLevel, 1.5f);
                }
                else if (GameManager.Instance.CurrentState == State.Splash)
                {
                    GameObject.Find("/Splash").GetComponent<Birkaut.UI.SplashHandler>().BlocksClear();
                }
            }
        }


        ///  Update score display
        internal void UpdateScore(int points)
        {
            Score += points;
            ScoreTMP.GetComponent<TMP_Text>().text = Score.ToString();
            delayScoreFade = true;
            if (!scoreVisible)
                StartCoroutine(GradientFade());
        }
        ///  Fade effect for score display
        private bool scoreVisible = false;
        private bool delayScoreFade = false;
        private IEnumerator GradientFade()
        {
            float increment = 0.01f;
            Color[] gradient = { new Color(0, 1, 0.2457f, 0), new Color(1, 0.7541699f, 0, 0), new Color(0, 0.4669724f, 1, 0), new Color(1, 0, 0.8515973f, 0) };
            scoreVisible = true;
            for (float i = 0f; i <= 1; i += increment)
            {
                yield return null;
                for (int j = 0; j <= 3; j++)
                    gradient[j].a = i;
                ScoreTMP.GetComponent<TMP_Text>().colorGradient = new VertexGradient(gradient[0], gradient[1], gradient[2], gradient[3]);
            }
            while (delayScoreFade)
            {
                delayScoreFade = false;
                yield return new WaitForSeconds(1f);
            }
            for (float i = 1f; i >= 0; i -= increment)
            {
                yield return null;
                for (int j = 0; j <= 3; j++)
                    gradient[j].a = i;
                ScoreTMP.GetComponent<TMP_Text>().colorGradient = new VertexGradient(gradient[0], gradient[1], gradient[2], gradient[3]);
            }
            //Debug.Log("Score transp. alpha:" + gradient[0].a);
            scoreVisible = false;
        }

        private void SetEffectTime(ref float timer, float seconds, BlockEffect effect)
        {
            timer = seconds;
            if (ballStats != null)
                ballStats.Update(effect, (int)seconds);
        }
        /// Big ball effect
        internal float effectBigballSeconds = 0;
        internal void EffectBigBall()
        {
            if (effectBigballSeconds > 0) // Effect already active, add time
                SetEffectTime(ref effectBigballSeconds, effectBigballSeconds + Magic.effectBigballDuration, BlockEffect.Bigball);
            else // Start effect
                StartCoroutine(EffectBigballRoutine());
        }
        private IEnumerator EffectBigballRoutine()
        {
            SetEffectTime(ref effectBigballSeconds, Magic.effectBigballDuration, BlockEffect.Bigball);
            while (effectBigballSeconds > 0)
            {
                SetEffectTime(ref effectBigballSeconds, --effectBigballSeconds, BlockEffect.Bigball);
                yield return new WaitForSeconds(1f);
            }
        }

        /// Penetrating ball effect
        internal float effectPenetratorSeconds = 0;
        internal void EffectPenetrator()
        {
            if (effectPenetratorSeconds > 0) // Effect already active, add time
                SetEffectTime(ref effectPenetratorSeconds, effectPenetratorSeconds + Magic.effectPenetratorDuration, BlockEffect.Penetrator);
            else // Start effect
            {
                foreach (GameObject ball in Balls)
                    ball.GetComponent<SpriteRenderer>().sprite = ball.GetComponent<BallHandler>().penetratorSprite;
                StartCoroutine(EffectPenetratorRoutine());
            }
        }
        private IEnumerator EffectPenetratorRoutine()
        {
            SetEffectTime(ref effectPenetratorSeconds, Magic.effectPenetratorDuration, BlockEffect.Penetrator);
            while (effectPenetratorSeconds > 0)
            {
                SetEffectTime(ref effectPenetratorSeconds, --effectPenetratorSeconds, BlockEffect.Penetrator);
                yield return new WaitForSeconds(1f);
            }
            foreach (GameObject ball in Balls)
                ball.GetComponent<SpriteRenderer>().sprite = ball.GetComponent<BallHandler>().normalSprite;
        }

        public BallHandler CreateBall(Vector2 pos)
        {
            GameObject newBall = Instantiate(ballPF, pos, Quaternion.identity, ballsGo.transform);
            Balls.Add(newBall);
            BallHandler handler = newBall.GetComponent<BallHandler>();
            newBall.name = "Ball" + ++ballId;
            handler.Id = ballId;
            newBall.GetComponent<CircleCollider2D>().enabled = true;
            newBall.GetComponent<SpriteRenderer>().color = GameManager.Instance.CurrentState == State.Splash ? Magic.splashBallColor : Magic.ballColor;
            return handler;
        }

        internal void EffectMultiball(Collision2D c)
        {
            float offset = 1f;
            GameObject oldBall = c.collider.gameObject;
            BallHandler oldBallHandler = c.collider.GetComponent<BallHandler>();
            // Find position slighty offset from oldBall
            Vector2 pos = oldBall.transform.position;
            Vector2 oldBallVelo = c.rigidbody.linearVelocity;
            pos.x = oldBallVelo.x >= 0 ? pos.x - offset : pos.x + offset;
            pos.y = oldBallVelo.y >= 0 ? pos.y - offset : pos.y + offset;
            var newBall = CreateBall(pos);
            // Previous bat
            if (oldBallHandler.PreviousBatTag != null)
            {
                var previousBat = GameObject.FindWithTag(oldBallHandler.PreviousBatTag).GetComponent<BatHandler>();
                newBall.followBat = previousBat;
                newBall.PreviousBatTag = previousBat.tag;
            }
            newBall.doFollowBat = false;
            // Set opposite motion from oldBall
            newBall.GetComponent<Rigidbody2D>().linearVelocity = -oldBallVelo;
        }

        private void Cleanup()
        {
            foreach (var b in Blocks)
                GameObject.Destroy(b);
            Blocks.Clear();
            foreach (var b in Bats)
                GameObject.Destroy(b);
            Bats.Clear();
            foreach (var b in Balls)
                GameObject.Destroy(b);
            Balls.Clear();
            Score = 0;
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