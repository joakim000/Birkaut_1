using Birkaut.Data;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using Birkaut.MagicNumbers;
using Birkaut.Game;
using Birkaut.Core;
using Birkaut.Enums;

namespace Birkaut.UI
{
    public class CpInfo : MonoBehaviour, IPointerClickHandler
    {
        //public GameObject infoPF;
        //private Campaign cp;

        private int cpIndex;
        public TMP_Text cpName;
        public TMP_Text levelCount;
        public TMP_Text highScore;
        public GameObject previewParent;

        public GameObject blockPF;
        private int previewId = 0;
        private float previewScale = 5f;
        private Dictionary<int, Preview> previews = new();

        private GameManager gm = GameManager.Instance;

        void Start()
        {
        
        }

        void Update()
        {
        
        }

        internal void SetCampaign(int cpIndex, Campaign cp, int count)
        {
            this.cpIndex = cpIndex;
            gameObject.name = "CpInfo" + cpIndex;
            cpName.text = cp.Name;
            levelCount.text = (cp.levels.Count + cp.autoLevels.Count).ToString() + " levels (" + cp.levels.Count + ":" + cp.autoLevels.Count + ")";
            string hsPlayers = "";
            foreach (string player in cp.hs.Scores[0].players) hsPlayers += player + " ";
            highScore.text = "Can you beat the " + cp.hs.Scores[0].score.ToString() + " set by " + hsPlayers + "?";

            previewParent = GameObject.Find("/Previews");
            for (int i = 0; i < 4; i++)
            {
                (bool success, Level lvl) = cp.NextLevel();
                if (success)
                    CreatePreview(lvl);
                else
                    break;
            }

            bool leftCol = count % 2 != 0;
            float yPos = (Mathf.Floor((count-1) / 2)) * -300; 
            if (leftCol)
            {
                gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(0, 1);
                gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(0, 1);
                gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, yPos);
            }
            else
            {
                gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(1, 1);
                gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(1, 1);
                gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector3(-840, yPos);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("Click on cpinfo " + cpIndex);
            PlayCampaign(cpIndex);
        }

        private void PlayCampaign(int index)
        {
            gm.Tries = (int)Magic.tries;
            bool setCpResult = gm.SetCp(index);
            gm.CurrentCp.Reset();
            bool setLevelResult = gm.SetNextLevel();
            Debug.Log("setCpResult:" + setCpResult + " setLevelResult:" + setLevelResult);
            if (setCpResult && setLevelResult)
                gm.SwitchState(State.InGame, 0f);
        }



        private void CreatePreview(Level level)
        {
            int id = previewId++;
            Preview p = new Preview(id, level);
            previews.Add(id, p);
            GenerateGrid(p.level, p);
            //p.go.transform.SetParent(previewParent.transform);
            p.go.transform.SetParent(this.transform);
            p.blocksGo.transform.SetParent(p.go.transform, false);
            p.go.transform.position = new Vector2(50 + (id * 140), -110);
        }


        private void GenerateGrid(Level lvl, Preview p)
        {
            Debug.Log("Build preview");
            Queue<Vector2> positions = LevelUtil.CalculateBlockPositions(lvl.Rows, lvl.Cols, previewScale);
            Queue<HexBlock> buildBlocks = new Queue<HexBlock>(lvl.Blocks);
            int nextId = 0;
            //Debug.Assert(positions.Count == buildBlocks.Count, "Positions.Count did not match buildBlocks.Count");
            //Debug.Assert(positions.Count >= buildBlocks.Count, "Positions.Count < buildBlocks.Count, won't fit");
            while (positions.Count > 0)
            {
                HexBlock nextBlock = buildBlocks.Dequeue();
                GameObject newBlock = Instantiate(blockPF, positions.Dequeue(), Quaternion.identity, p.blocksGo.transform);
                p.blocks.Add(newBlock);
                BlockHandler handler = newBlock.GetComponent<BlockHandler>();
                newBlock.transform.localScale = new Vector3(Magic.blockSize * previewScale, Magic.blockSize * previewScale);

                //handler.EditBoard = this;
                handler.Id = nextId++;
                newBlock.name = "HexBlock" + handler.Id;
                handler.MaxHp = nextBlock.hp;
                handler.ScorePoints = nextBlock.score;
                handler.Effect = nextBlock.effect;
                newBlock.GetComponent<SpriteRenderer>().color = nextBlock.color;
            }
        }


    }
    internal class Preview
    {

        public List<GameObject> blocks { get; set; }
        public GameObject blocksGo;
        public GameObject go;
        public Level level;
        public GameObject canvas;


        public Preview(int id, Level level)
        {
            this.blocks = new();
            this.blocksGo = new GameObject("Blocks");
            this.level = level;
            this.go = new GameObject("Preview" + id);
        }
    }
}
