namespace Birkaut.Edit
{

    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using Birkaut.Data;
    using Birkaut.MagicNumbers;
    using Birkaut.Storage;
    using Birkaut.Game;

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

    internal delegate void EditBtnClick(Preview p);

    public class PreviewHandler : MonoBehaviour
    {
        /// Prefabs
        public GameObject PreviewUI_PF;
        public GameObject blockPF;
        //public GameObject canvas;
        public Button xmlBtn;


        int previewId = 0;
        float previewScale = 0.3f;
        Campaign cp;
        //List<Vector2> previewPositions = new();
        List<(Vector2 A, Vector2 B)> previewPositions = new();
        Dictionary<int, Preview> previews = new();

        void Start()
        {
            //canvas = GameObject.Find("/Canvas");

            xmlBtn.onClick.AddListener(XmlBtnClicked);

            cp = Campaign.Cp1();
            //previewPositions.Add((new Vector2(-13f, 5f), new Vector2(282f, 707.5f)));
            //previewPositions.Add((new Vector2(0f, 5f), new Vector2(726f, 707.5f)));
            //previewPositions.Add((new Vector2(13f, 5f), new Vector2(1170f, 707.5f)));
            //previewPositions.Add((new Vector2(-13f, -5f), new Vector2(282f, 367f)));
            //previewPositions.Add((new Vector2(0f, -5f), new Vector2(726f, 367f)));
            //previewPositions.Add((new Vector2(13f, -5f), new Vector2(1170f, 367f)));

            previewPositions.Add((new Vector2(-13.75f, 6.5f), new Vector2(282f, 707.5f)));
            previewPositions.Add((new Vector2(1.5f, 6.5f), new Vector2(726f, 707.5f)));
            previewPositions.Add((new Vector2(14.5f, 6.5f), new Vector2(1170f, 707.5f)));
            previewPositions.Add((new Vector2(-13.75f, -4.3f), new Vector2(282f, 367f)));
            previewPositions.Add((new Vector2(1.5f, -4.3f), new Vector2(726f, 367f)));
            previewPositions.Add((new Vector2(14.5f, -4.3f), new Vector2(1170f, 367f)));


            while (true)
            {
                (bool success, Level lvl) = cp.NextLevel();
                if (success)
                    LoadPreview(lvl);
                else
                    break;
            }

            //LoadPreview(new Level(Magic.lvl1));
            //LoadPreview(new Level(Magic.lvl2));
            //LoadPreview(new Level(Magic.lvl3));
        }

        void Update()
        {

        }

        void XmlBtnClicked()
        {
            //string cpXml = BaSerialization.EffectsToXml(EffectData.effectDefaults);
            string cpXml = BaSerialization.CampaignToXml(cp);
            Debug.Log(cpXml);
        }
        void Edit(Preview p) { }

        void LoadPreview(Level level)
        {
            int id = previewId++;
            Preview p = new Preview(id, level);
            previews.Add(id, p);
            GenerateGrid(p.level, p);
            p.go.transform.SetParent(this.transform);
            p.blocksGo.transform.SetParent(p.go.transform, false);
            p.go.transform.position = previewPositions[id].A;
            // UI
            p.canvas = Instantiate(PreviewUI_PF, p.go.transform.position, Quaternion.identity, p.go.transform);
            p.canvas.name = "Canvas";
            GameObject ui = p.go.transform.Find("Canvas/Controls").gameObject;
            ui.transform.position = previewPositions[id].B;
            ui.transform.Find("Name").GetComponent<TMP_Text>().text = p.level.Name;
            Button edit = ui.transform.Find("Button/Edit").GetComponent<Button>();
            //edit.onClick.AddListener()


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
}