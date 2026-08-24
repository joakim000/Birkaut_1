namespace Birkaut.Game
{

    using System.Collections;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using Birkaut.MagicNumbers;
    using Birkaut.Edit;
    using Birkaut.Enums;
    using Birkaut.Sound;

    public class BlockHandler : MonoBehaviour, IPointerClickHandler
    {

        /// Prefabs
        public GameObject ShrapnelPF;


        public BoardHandler Board { get; set; }
        public EditHandler EditBoard { get; set; }
        private AudioSource sfx;
        private SoundManager sm = SoundManager.Instance;

        // Effect icons
        public Sprite iconUnbreakable;
        public Sprite iconOneUp;
        public Sprite iconFlash;
        public Sprite iconCannon;
        public Sprite iconBigbat;
        public Sprite iconMagnet;
        public Sprite iconSticky;
        public Sprite iconTinybat;
        public Sprite iconMultiball;
        public Sprite iconPenetrator;
        public Sprite iconBigball;
        public int Id { get; set; }
        public int MaxHp { get; set; }
        public int ScorePoints { get; set; }
        public BlockEffect Effect { get; set; }

        //private Image icon;
        private SpriteRenderer icon;

        int currentHp;

        private void Awake()
        {
            gameObject.transform.localScale = new Vector3(Magic.blockSize * Magic.scale, Magic.blockSize * Magic.scale);
            //icon = gameObject.GetComponent<Image>();
            icon = gameObject.transform.Find("Icon").GetComponent<SpriteRenderer>();
            sfx = GetComponent<AudioSource>();

        }

        void Start()
        {
            currentHp = MaxHp;
        }

        //void Update() { }

        public void SetIcon()
        {
            switch (Effect)
            {
                case BlockEffect.X:
                    return;
                case BlockEffect.Normal:
                    return;
                case BlockEffect.Normal2:
                    return;
                case BlockEffect.Normal3:
                    return;
                case BlockEffect.Unbreakable:
                    icon.sprite = iconUnbreakable;
                    break;
                case BlockEffect.OneUp:
                    icon.sprite = iconOneUp;
                    break;
                case BlockEffect.Flash:
                    icon.sprite = iconFlash;
                    break;
                case BlockEffect.Cannon:
                    icon.sprite = iconCannon;
                    break;
                case BlockEffect.Bigbat:
                    icon.sprite = iconBigbat;
                    break;
                case BlockEffect.Magnet:
                    icon.sprite = iconMagnet;
                    break;
                //case BlockEffect.Sticky:
                //    icon.sprite = iconSticky;
                //    break;
                case BlockEffect.Tinybat:
                    icon.sprite = iconTinybat;
                    break;
                case BlockEffect.Multiball:
                    icon.sprite = iconMultiball;
                    break;
                case BlockEffect.Penetrator:
                    icon.sprite = iconPenetrator;
                    break;
                case BlockEffect.Bigball:
                    icon.sprite = iconBigball;
                    break;
                default:
                    return;
            }
            icon.color = Color.black;
            icon.enabled = true;
        }

        private void OnCollisionEnter2D(Collision2D c)
        {
            // Removal collsion
            if (c.transform.CompareTag("Ball") || c.transform.CompareTag("CannonShot") || c.transform.CompareTag("FlashShrapnel"))
            {
                //if (c.transform.CompareTag("FlashShrapnel")) Debug.Log("Hit by shrapnel, block:" + Id);
                //if (c.transform.CompareTag("CannonShot")) Debug.Log("Hit by cannon, block:" + Id);
                // Score
                if (MaxHp > 0) // guard against blocks with 0 maxhp. shouldn't exist, but if they do let's skip updating score instead of div by 0.
                    Board.UpdateScore(ScorePoints / MaxHp);

                // Block hit / removal
                if (Effect != BlockEffect.Unbreakable) // Unbreakable blocks are never destroyed
                {
                    currentHp--;
                    if (currentHp == 0)
                    {
                        Board.Blocks.Remove(Board.Blocks.Find(x => x.GetComponent<BlockHandler>().Id.Equals(Id)));
                        Board.BlockCounter();
                        sfx.PlayOneShot(sm.FromList(sm.sfx_blockDestroyed));
                        StartCoroutine(AnimateDestruction());
                    }
                }
            }
            // Effectblock collision (Effects are when hit by ball, not activated when hit by cannon or flashshrapnel)
            if (c.transform.CompareTag("Ball"))
            {
                string batTag = "";
                if (Effect != BlockEffect.Normal)
                {
                    batTag = c.rigidbody.GetComponent<BallHandler>().PreviousBatTag;
                }
                switch (Effect)
                {
                    // Game effects
                    case BlockEffect.OneUp:
                        Board.AddOrRemoveTries(1);
                        break;
                    case BlockEffect.Flash:
                        EffectFlash(c);
                        break;
                    // Bat effects
                    case BlockEffect.Cannon:
                        if (!Magic.testing)
                            GameObject.FindWithTag(batTag).GetComponent<BatHandler>().EffectCannon();
                        else
                        {
                            GameObject.FindWithTag("Bat0").GetComponent<BatHandler>().EffectCannon();
                            GameObject.FindWithTag("Bat1").GetComponent<BatHandler>().EffectCannon();
                            GameObject.FindWithTag("Bat2").GetComponent<BatHandler>().EffectCannon();
                            GameObject.FindWithTag("Bat3").GetComponent<BatHandler>().EffectCannon();
                        }
                        break;
                    case BlockEffect.Bigbat:
                        GameObject.FindWithTag(batTag).GetComponent<BatHandler>().EffectBig();
                        break;
                    case BlockEffect.Tinybat:
                        GameObject.FindWithTag(batTag).GetComponent<BatHandler>().EffectTiny();
                        break;
                    case BlockEffect.Magnet:
                        GameObject.FindWithTag(batTag).GetComponent<BatHandler>().EffectMagnet();
                        break;
                    case BlockEffect.Sticky:
                        GameObject.FindWithTag(batTag).GetComponent<BatHandler>().EffectSticky();
                        break;
                    // Ball effects
                    case BlockEffect.Multiball:
                        Board.EffectMultiball(c);
                        break;
                    case BlockEffect.Penetrator:
                        Board.EffectPenetrator();
                        break;
                    case BlockEffect.Bigball:
                        Board.EffectBigBall();
                        break;
                }
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("Click on block " + Id);
            if (EditBoard != null)
                EditBoard.UpdateBlock(this);
        }

        void EffectFlash(Collision2D c)
        {
            for (int angle = 30; angle <= 330; angle += 60)
                //for (int angle = 0; angle <= 359; angle += 30)
                _ = StartCoroutine(GenerateShrapnel(c, Quaternion.Euler(0, 0, angle)));
        }

        IEnumerator GenerateShrapnel(Collision2D c, Quaternion rot)
        {
            Vector3 startingDirection = rot * Vector2.up;
            Vector2 pos = c.transform.position;
            pos *= startingDirection;

            GameObject newShot = Instantiate(ShrapnelPF, pos, rot, Board.ShotGo.transform);
            newShot.tag = "FlashShrapnel";
            yield return new WaitForSeconds(0.05f);
            //Debug.Log("Shrapnel created");
        }

        IEnumerator AnimateDestruction()
        {
            GetComponent<Collider2D>().enabled = false;
            SpriteRenderer rend = GetComponent<SpriteRenderer>();
            for (float i = 1f; i < 1.02f; i += 0.001f) // Grow a bit
            {
                transform.localScale = new Vector2(transform.localScale.x * i, transform.localScale.y * i);
                yield return null;
            }
            for (float i = 1f; i > 0f; i -= 0.001f) // Shrink while fading
            {
                transform.localScale = new Vector2(transform.localScale.x * i, transform.localScale.y * i);
                rend.color = new Vector4(rend.color.r, rend.color.g, rend.color.b, i);
                yield return null;
            }
            Destroy(this.gameObject);
        }
    }
}