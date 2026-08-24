namespace Birkaut.Game
{

    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using Birkaut.Enums;
    using Birkaut.Player;
    //using Birkaut.Data;
    using Birkaut.MagicNumbers;
    using Birkaut.Sound;


    public class BatHandler : MonoBehaviour
    {
        // Prefabs
        public GameObject ShotPF;

        [Header("Bat Properties")]
        public int Id { get; set; }
        public BatCardinal Cardinal { get; set; }

        [Header("Inputs")]
        public bool InputsActive { get; set; }
        public float RotateInput { get; set; }
        private Vector2 moveForce;

        private SoundManager sm = SoundManager.Instance;

        [System.NonSerialized]
        public BaPlayer player;
        //public RaycastHit hit;
        private Rigidbody2D rb;
        private SpriteRenderer rend;
        [System.NonSerialized]
        public float currentMaxForce;
        public Queue<GameObject> ballsToLaunch { get; set; }
        [System.NonSerialized]
        public BoardHandler board;
        private AudioSource sfx;
        public Coroutine coroutineMultiball;
        private Coroutine coroutineBigbat;
        private Coroutine coroutineTinybat;
        private Coroutine coroutineStickybat;
        private Coroutine coroutineMagnetbat;

        // Effect fields
        private float normalSize;
        private float bigSize;
        private float tinySize;
        private bool cannonActive = false;

        internal EffectStats stats;
        
        private void Awake()
        {
            ballsToLaunch = new Queue<GameObject>();
            rb = GetComponent<Rigidbody2D>();
            rend = GetComponent<SpriteRenderer>();
            //normalSize = transform.localScale.y; // Capsule
            normalSize = transform.localScale.x;
            bigSize = normalSize * 1.7f;
            tinySize = normalSize * 0.7f;
            rb.mass = Magic.batMass;
            sfx = GetComponent<AudioSource>();
        }

        void Start()
        {
            // Magnet effect disabled
            GetComponent<CircleCollider2D>().enabled = false;
            GetComponent<PointEffector2D>().enabled = false;
            InputsActive = true;  // Inputs inactive until set by playerobject // Not working for some reason, set true for now
        }
        private void Update()
        {
            // Cannon visual
            if (!cannonActive && effectCannonShots > 0)
            {
                cannonActive = true;
                rend.color = Magic.batColorCannon;
            }
            else if (cannonActive && effectCannonShots <= 0)
            {
                cannonActive = false;
                rend.color = Magic.batColor;
            }
        }
        private void FixedUpdate()
        {
            rb.AddForce(moveForce);
        }
        internal void SetCardinal(BatCardinal bc)
        {
            Cardinal = bc;
            switch (bc)
            {
                case BatCardinal.N:
                case BatCardinal.S:
                    GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                    break;
                case BatCardinal.W:
                case BatCardinal.E:
                    GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
                    break;
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.hotPink;
            Gizmos.DrawRay(transform.position, transform.right.normalized * 5f);
        }

        public void PositionMove(Vector2 posInput)
        {
            //Debug.Log("Positionmove " + " " + this.tag + " " + posInput.ToString());
            switch (Cardinal)
            {
                case BatCardinal.N:
                case BatCardinal.S:
                    //Vector3 inputVector = new Vector3(posInput.x, 0, 50);
                    //Vector3 screenToWorld = Camera.main.ScreenToWorldPoint(inputVector);
                    //Vector3 moveVector = new Vector3(screenToWorld.x, -17, 0);
                    rb.MovePosition(new Vector3(Camera.main.ScreenToWorldPoint(new Vector3(posInput.x, 0, 50)).x, -17, 0));
                    break;
                case BatCardinal.W:
                case BatCardinal.E:
                    //Vector3 inputVector = new Vector3(0, posInput.y, 50);
                    //Vector3 screenToWorld = Camera.main.ScreenToWorldPoint(inputVector);
                    //Vector3 moveVector = new Vector3(-17, screenToWorld.y, 0);
                    rb.MovePosition(new Vector3(-17, Camera.main.ScreenToWorldPoint(new Vector3(0, posInput.y, 50)).y, 0));
                    break;
            }
        }

        private enum MoveAxis { x, y };
        public void PhysicsMove(Vector2 moveInput)
        {
            //Debug.Log("Physicsmove " + " " + this.tag + " " + moveInput.ToString());

            if (Cardinal == BatCardinal.N || Cardinal == BatCardinal.S)
            {
                float input = moveInput.x;
                float velo = rb.linearVelocityX;
                PhysicsMoveCalc(input, velo, MoveAxis.x);
            }
            else  // BatCardinal.E || .W
            {
                float input = moveInput.y;
                float velo = rb.linearVelocityY;
                PhysicsMoveCalc(input, velo, MoveAxis.y);
            }
        }
        private void PhysicsMoveCalc(float input, float velo, MoveAxis axis)
        {
            // Get current speed 
            float currentSpeed = Mathf.Abs(velo);
            // Normalized speed factor
            float speedFactor = Mathf.InverseLerp(0, Magic.batLinearMaxSpeed, currentSpeed);
            // Increase drag and reduce accelerating force with speed
            rb.linearDamping = Mathf.Lerp(Magic.batLinearDampMin, Magic.batLinearDampMax, speedFactor);
            currentMaxForce = Mathf.Lerp(Magic.batLinearMaxForce, 0, speedFactor);
            switch (axis)
            {
                case MoveAxis.x:
                    if (velo == 0 || (Mathf.Sign(velo) != Mathf.Sign(input)))
                        moveForce = new Vector2((Magic.batLinearMaxForce * input), 0);
                    else
                        moveForce = new Vector2((currentMaxForce * input), 0);
                    break;
                case MoveAxis.y:
                    if (velo == 0 || (Mathf.Sign(velo) != Mathf.Sign(input)))
                        moveForce = new Vector2(0, (Magic.batLinearMaxForce * input));
                    else
                        moveForce = new Vector2(0, (currentMaxForce * input));
                    break;
            }
        }
        public void LaunchBall()
        {
            Debug.Log("Launchball: count:" + ballsToLaunch.Count);
            if (ballsToLaunch.Count > 0)
            {
                var ball = ballsToLaunch.Dequeue();
                ball.GetComponent<BallHandler>().Launch();
                ball.GetComponent<CircleCollider2D>().enabled = true;
            }
        }

        //int cannonLaunchAttempts = 0;
        public void FireCannon()
        {
            //Debug.Log("Cannon triggered " + ++cannonLaunchAttempts + ", shots: " + effectCannonShots + " ballsToLaunch:" + ballsToLaunch.Count);
            if (effectCannonShots > 0 && ballsToLaunch.Count < 1)
            {
                //Debug.Log("Cannon launched, ammo: " + effectCannonShots);
                SetEffectTime(ref effectCannonShots, --effectCannonShots, BlockEffect.Cannon);
                Vector2 pos = transform.position;
                Quaternion rot = Quaternion.identity;
                float offset = Magic.batBallOffset * 2;
                switch (Cardinal)
                {
                    case BatCardinal.N:
                        pos.y -= offset;
                        rot = Quaternion.Euler(0, 0, 180);
                        break;
                    case BatCardinal.W:
                        pos.x += offset;
                        rot = Quaternion.Euler(0, 0, 270);
                        break;
                    case BatCardinal.S:
                        pos.y += offset;
                        rot = Quaternion.Euler(0, 0, 0);
                        break;
                    case BatCardinal.E:
                        pos.x -= offset;
                        rot = Quaternion.Euler(0, 0, 90);
                        break;
                }
                GameObject newShot = Instantiate(ShotPF, pos, rot, board.ShotGo.transform);
                sfx.PlayOneShot(sm.FromList(sm.sfx_cannon));
                newShot.tag = "CannonShot";
            }
        }

        private void OnCollisionEnter2D(Collision2D c)
        {
            if (c.transform.CompareTag("Ball"))
            {
                if (effectStickySeconds > 0)
                {
                    c.gameObject.GetComponent<CircleCollider2D>().enabled = false;
                    c.gameObject.GetComponent<BallHandler>().followBat = this;
                    c.gameObject.GetComponent<BallHandler>().doFollowBat = true;
                    ballsToLaunch.Enqueue(c.gameObject);
                }
                else
                {
                    sfx.PlayOneShot(sm.FromList(sm.sfx_ballBounceBat));
                }
            }
            else if (c.transform.CompareTag("Wall") || c.transform.CompareTag("Ob"))
            {
                //Debug.Log("Bat collision with:" + c.collider.name);
            }
        }
        private void SetEffectTime(ref float timer, float seconds, BlockEffect effect)
        {
            timer = seconds;
            stats.Update(effect, (int)seconds);
        }
        // Big bat effect
        private float effectBigSeconds = 0;
        internal void EffectBig()
        {
            if (effectTinySeconds > 0)                 // Big cancels tiny
                SetEffectTime(ref effectTinySeconds, 0, BlockEffect.Tinybat);
            else if (effectBigSeconds > 0) // Effect already active, add time
                SetEffectTime(ref effectBigSeconds, effectBigSeconds + Magic.effectBigDuration, BlockEffect.Bigbat);
            else // Start effect
                coroutineBigbat = StartCoroutine(EffectBigRoutine());
        }
        private IEnumerator EffectBigRoutine()
        {
            SetEffectTime(ref effectBigSeconds, Magic.effectBigDuration, BlockEffect.Bigbat);
            sfx.PlayOneShot(sm.FromList(sm.sfx_batGrow));
            for (float i = 0; i <= 1; i += 0.01f)
            {
                //transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(normalSize, bigSize, i)); // Capsule bat
                transform.localScale = new Vector3(Mathf.Lerp(normalSize, bigSize, i), transform.localScale.y);
                yield return null;
            }
            while (effectBigSeconds > 0)
            {
                SetEffectTime(ref effectBigSeconds, --effectBigSeconds, BlockEffect.Bigbat);
                yield return new WaitForSeconds(1f);
            }
            sfx.PlayOneShot(sm.FromList(sm.sfx_batShrink));
            for (float i = 0; i <= 1; i += 0.01f)
            {
                if (effectBigSeconds == 0) // Don't keep shrinking if effect is active again
                    //transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(bigSize, normalSize, i)); // Capsule bat
                    transform.localScale = new Vector3(Mathf.Lerp(bigSize, normalSize, i), transform.localScale.y);
                yield return null;
            }
        }

        // Tiny bat effect
        private float effectTinySeconds = 0;
        internal void EffectTiny()
        {
            if (effectBigSeconds > 0)      // Tiny cancels big
                SetEffectTime(ref effectBigSeconds, 0, BlockEffect.Bigbat);
            else if (effectTinySeconds > 0) // Effect already active, add time
                SetEffectTime(ref effectTinySeconds, effectTinySeconds+Magic.effectTinyDuration, BlockEffect.Tinybat);
            else // Start effect
                coroutineTinybat = StartCoroutine(EffectTinyRoutine());
        }
        private IEnumerator EffectTinyRoutine()
        {
            SetEffectTime(ref effectTinySeconds, Magic.effectTinyDuration, BlockEffect.Tinybat);
            sfx.PlayOneShot(sm.FromList(sm.sfx_batShrink));
            for (float i = 0; i <= 1; i += 0.01f)
            {
                //transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(normalSize, tinySize, i)); // Capsule bat
                transform.localScale = new Vector3(Mathf.Lerp(normalSize, tinySize, i), transform.localScale.y);
                yield return null;
            }
            while (effectTinySeconds > 0)
            {
                SetEffectTime(ref effectTinySeconds, --effectTinySeconds, BlockEffect.Tinybat);
                yield return new WaitForSeconds(1f);
            }
            sfx.PlayOneShot(sm.FromList(sm.sfx_batGrow));
            for (float i = 0; i <= 1; i += 0.01f)
            {
                if (effectTinySeconds == 0) // Don't keep shrinking if effect is active again
                                            //transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(tinySize, normalSize, i)); // Capsule bat
                    transform.localScale = new Vector3(Mathf.Lerp(tinySize, normalSize, i), transform.localScale.y);
                yield return null;
            }
        }

        // Cannon effect
        private float effectCannonShots = 0;
        internal void EffectCannon()
        {
            SetEffectTime(ref effectCannonShots, effectCannonShots+Magic.effectCannonShots, BlockEffect.Cannon);
        }

        // Sticky bat effect
        private float effectStickySeconds = 0;
        internal void EffectSticky()
        {
            if (effectStickySeconds > 0) // Effect already active, add time
                SetEffectTime(ref effectStickySeconds, effectStickySeconds + Magic.effectStickyDuration, BlockEffect.Sticky);
            else // Start effect
                coroutineStickybat = StartCoroutine(EffectStickyRoutine());
        }
        private IEnumerator EffectStickyRoutine()
        {
            SetEffectTime(ref effectStickySeconds, Magic.effectStickyDuration, BlockEffect.Sticky);
            while (effectStickySeconds > 0)
            {
                SetEffectTime(ref effectStickySeconds, --effectStickySeconds, BlockEffect.Sticky);
                yield return new WaitForSeconds(1f);
            }
        }

        // Magnet bat effect
        private float effectMagnetSeconds = 0;
        internal void EffectMagnet()
        {
            if (effectMagnetSeconds > 0) // Effect already active, add time
                SetEffectTime(ref effectMagnetSeconds, effectMagnetSeconds + Magic.effectMagnetDuration, BlockEffect.Magnet);
            else // Start effect
                coroutineMagnetbat = StartCoroutine(EffectMagnetRoutine());
        }
        private IEnumerator EffectMagnetRoutine()
        {
            SetEffectTime(ref effectMagnetSeconds, Magic.effectMagnetDuration, BlockEffect.Magnet);
            //MagnetPower(true);
            while (effectMagnetSeconds > 0)
            {
                SetEffectTime(ref effectMagnetSeconds, --effectMagnetSeconds, BlockEffect.Magnet);
                yield return new WaitForSeconds(1f);
            }
            MagnetPower(false);
        }

        private void MagnetPower(bool on)
        {
            Debug.Log(gameObject.name + " magnet " + on);
            GetComponent<CircleCollider2D>().enabled = on;
            GetComponent<PointEffector2D>().enabled = on;
        }

        public void WallOn(bool on)
        {
            switch (Cardinal)
            {
                case BatCardinal.S:
                    board.WallOn(on, GameObject.Find("/Walls/WallS"));
                    break;
                case BatCardinal.N:
                    board.WallOn(on, GameObject.Find("/Walls/WallN"));
                    break;
                case BatCardinal.W:
                    board.WallOn(on, GameObject.Find("/Walls/WallW"));
                    break;
                case BatCardinal.E:
                    board.WallOn(on, GameObject.Find("/Walls/WallE"));
                    break;
            }
        }

        private void Cleanup()
        {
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