namespace Birkaut.Game
{
    using UnityEngine;
    using Birkaut.MagicNumbers;
    using Birkaut.Core;
    using Birkaut.Enums;
    using Birkaut.Sound;
    //using Birkaut.Data;

    public class BallHandler : MonoBehaviour
    {
        public Sprite normalSprite;
        public Sprite penetratorSprite;

        public int Id { get; set; }
        Rigidbody2D rb;
        [System.NonSerialized]
        public bool doFollowBat;
        private bool bigBall;
        private bool ignoreBigballEffect;
        public BatHandler followBat { get; set; }
        public string PreviousBatTag { get; set; }
        private BoardHandler board;
        private AudioSource sfx;
        private SoundManager sm = SoundManager.Instance;


        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sfx = GetComponent<AudioSource>();
            board = GameObject.Find("/Board").GetComponent<BoardHandler>();
            doFollowBat = true;
            bigBall = false;
            ignoreBigballEffect = board.effectBigballSeconds > 0 ? true : false; // Don't become big if spawned while effect active     
            xLockTimeout = yLockTimeout = Magic.lockTimeout;
            normalSprite = GetComponent<SpriteRenderer>().sprite;

            transform.localScale = new Vector3(Magic.ballNormalScale, Magic.ballNormalScale);
            rb.mass = Magic.ballMass;
            rb.angularDamping = Magic.batLinearDampMin;
            sfx = GetComponent<AudioSource>();

        }
        void Start()
        {
        }

        void Update()
        {
            if (doFollowBat)
            {
                Vector2 pos = followBat.gameObject.transform.position;
                float offset = Magic.batBallOffset + (transform.localScale.x / 2);
                switch (followBat.Cardinal)
                {
                    case BatCardinal.N:
                        pos.y -= offset;
                        break;
                    case BatCardinal.W:
                        pos.x += offset;
                        break;
                    case BatCardinal.S:
                        pos.y += offset;
                        break;
                    case BatCardinal.E:
                        pos.x -= offset;
                        break;
                }
                gameObject.transform.position = pos;
            }

            // Big ball effect
            if (board != null)
            {
                if (bigBall && board.effectBigballSeconds <= 0)
                {
                    // Ball is big and effect is not active => set normal size
                    transform.localScale = new Vector3(Magic.ballNormalScale, Magic.ballNormalScale);
                    bigBall = false;
                }
                else if (!bigBall && board.effectBigballSeconds > 0 && !ignoreBigballEffect)
                {
                    // Ball is not big and effect is active => set big size
                    transform.localScale = new Vector3(Magic.ballBigScale, Magic.ballBigScale);
                    bigBall = true;
                } // If neither of these conditions then ball has correct size

                if (ignoreBigballEffect && board.effectBigballSeconds <= 0)
                    // Reset ignore when effect runs out 
                    ignoreBigballEffect = false;
            }
        }

        int xLockTimeout, yLockTimeout;
        Vector2 xUnlockdirection = Vector2.left;
        Vector2 yUnlockdirection = Vector2.down;
        bool xTriedUnlock, yTriedUnlock = false;
        private void FixedUpdate()
        {
            /// Detect axis lock X
            if (Mathf.Abs(rb.linearVelocityX) == 0f) // Low velocity in axis, could be locked. Count down timeout.
            {
                //Debug.Log("linearVelocityX:" + rb.linearVelocityX + "xLockTimeout:" + xLockTimeout);
                xLockTimeout--;
                if (xLockTimeout <= 0) // Timeout expired. Can be < 0 if unlock has failed previously
                {
                    xUnlockdirection = xTriedUnlock ? xUnlockdirection * -1f : xUnlockdirection; // Reverse direction if tried already. Switches back/forth as long condition is true.
                    rb.AddForce(xUnlockdirection * Magic.unlockImpulse, ForceMode2D.Impulse);    // Add an impulse to try and unlock
                    xTriedUnlock = true;                                                         // A try has been made
                    Debug.Log("Tried to unlock X: " + xUnlockdirection * Magic.unlockImpulse);
                }
            }
            else // No lock
            {
                xLockTimeout = Magic.lockTimeout;  // Reset timeout
                xTriedUnlock = false;              // Reset tried previously
            }
            /// Detect axis lock Y
            if (Mathf.Abs(rb.linearVelocityY) == 0f) // Low velocity in axis, could be locked. Count down timeout.
            {
                //Debug.Log("linearVelocityY:" + rb.linearVelocityY + "yLockTimeout:" + yLockTimeout);
                yLockTimeout--;
                if (yLockTimeout <= 0) // Timeout expired. Can be < 0 if unlock has failed previously
                {
                    yUnlockdirection = yTriedUnlock ? yUnlockdirection * -1f : yUnlockdirection; // Reverse direction if tried already. Switches back/forth as long condition is true.
                    rb.AddForce(yUnlockdirection * Magic.unlockImpulse, ForceMode2D.Impulse);    // Add an impulse to try and unlock
                    yTriedUnlock = true;                                                         // A try has been made
                    Debug.Log("Tried to unlock Y: " + yUnlockdirection * Magic.unlockImpulse);
                }
            }
            else // No lock
            {
                yLockTimeout = Magic.lockTimeout;  // Reset timeout
                yTriedUnlock = false;              // Reset tried previously
            }

            // Limit min/max speed
            rb.linearVelocity = Lib.Util.ClampMagnitude(rb.linearVelocity, Magic.ballHardMinSpeedStart, Magic.ballHardMaxSpeedStart);
            rb.linearVelocityX = MoreMovement(rb.linearVelocityX);
            rb.linearVelocityY = MoreMovement(rb.linearVelocityY);
        }
        float MoreMovement(float velo)
        {
            //if (Mathf.Abs(velo) > Magic.ballHardMaxSpeedStart)
            //{
            //    return Magic.ballHardMaxSpeedStart * Mathf.Sign(velo);
            //}
            //else 
            if (Mathf.Abs(velo) < 2)
            {
                return 2 * Mathf.Sign(velo);
            }
            else
            {
                return velo;
            }
        }

        public void Launch()
        {
            doFollowBat = false;
            //GetComponent<Rigidbody2D>().AddForce(followBat.transform.right * Magic.launchImpulse, ForceMode2D.Impulse);
            GetComponent<Rigidbody2D>().linearVelocity = followBat.transform.up * Magic.launchImpulse;
        }

        // This can launch at 45 and -45 deg from bat normal. Every other input => 0 deg.
        public void Launch(float angle)
        {
            doFollowBat = false;
            Vector2 launchVector = followBat.transform.right;
            switch (angle)
            {
                case 45:
                    launchVector.x -= 0.5f;
                    launchVector.y -= 0.5f;
                    Debug.Log("Launch45, vector: " + launchVector);
                    break;
                case -45:
                    launchVector.x -= 0.5f;
                    launchVector.y += 0.5f;
                    Debug.Log("Launch-45, vector: " + launchVector);
                    break;
            }
            //GetComponent<Rigidbody2D>().AddForce(launchVector * Magic.launchImpulse, ForceMode2D.Impulse);
            GetComponent<Rigidbody2D>().linearVelocity = launchVector * Magic.launchImpulse;
        }

        public void Ballbounce(Collision2D c)
        {
            //  Ballbounce2 collider:WallS Othercollider:Ball0
            //Debug.Log("Ballbounce2 collider:" + c.collider.name + " Othercollider:" + c.otherCollider.name);

            // Collision with Ob => lost ball
            if (c.collider.CompareTag("Ob"))
            {
                board.Balls.RemoveAll(x => x.GetComponent<BallHandler>().Id == this.Id);
                Debug.Log("Drained, balls in play: " + board.Balls.Count);

                // Alternatively handled in BoardHandler.Update()
                if (board.Balls.Count < 1) // No balls in play (consider multiball)
                {
                    if (GameManager.Instance.Drain(board.Score))
                    { // If true game is not over, init new ball
                        Debug.Log("(Ballhandler) Got true from GM - Game not over. Reset and Init ball");
                        board.NextTry(GameObject.FindWithTag(PreviousBatTag).GetComponent<BatHandler>());
                    }
                }
                Destroy(this.gameObject); // This ball is lost
            }
            else
            {
                if (c.collider.CompareTag("Block") && board.effectPenetratorSeconds > 0)
                {
                    Debug.Log("Penetrator collision");
                    rb.linearVelocity = -(c.relativeVelocity);
                }
                else
                {   // Attempt at fun ball dynamics
                    string log = "Ball/" + c.collider.gameObject.name + " ballvelo:" + rb.linearVelocity + " relative:" + c.relativeVelocity + "\n";
                    var reflectedDirection =
                    Vector2.Reflect(c.relativeVelocity, c.contacts[0].normal);
                    //Vector2.Reflect(rb.linearVelocity, c.contacts[0].normal);
                    rb.linearVelocity = -reflectedDirection;
                    log += "ballvelo after reflect:" + rb.linearVelocity + "\n";
                    var forceToAdd = -reflectedDirection * Magic.batReflectMult;
                    log += "AddForce:" + forceToAdd + "\n";
                    rb.AddForce(forceToAdd, ForceMode2D.Impulse);
                    log += "ballvelo after AddForce:" + rb.linearVelocity + "\n";
                    //Debug.Log(log);
                }
                // Store which bat was hit 
                if (c.collider.tag.Length >= 3 && c.collider.tag.Substring(0, 3) == "Bat")
                {
                    PreviousBatTag = c.collider.tag;
                }
            }
        }

        private void OnCollisionEnter2D(Collision2D c)
        {
            Ballbounce(c);
        }




    }
}