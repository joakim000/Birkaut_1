namespace Birkaut.Edit
{

    using UnityEngine;
    using UnityEngine.UI;
    using System.Collections.Generic;
    using TMPro;
    using System;
    using Birkaut.Game;
    using Birkaut.Enums;
    using Birkaut.Data;
    using Birkaut.MagicNumbers;
    using Birkaut.Storage;
    using Birkaut.Lib;

    public class EditHandler : MonoBehaviour
    {
        public static AutoLevel editGrid = new("", 37, 33, 1f);         // Max size 27,45

        // Prefabs
        public GameObject blockPF;

        // Object that handles near-UI stuff
        EditCanvasHandler canvas;

        public List<GameObject> blocks { get; set; }
        GameObject blocksGo;
        Level currentLevel;
        EditorTool tool;
        //List<Color> colors { get; set; }

        private void Awake()
        {
            StoreData.InitList();
            blocks = new();
            blocksGo = GameObject.Find("/EditBoard/Blocks");
            canvas = GameObject.Find("/EditCanvas").GetComponent<EditCanvasHandler>();
            tool = EditorTool.Brush;
            Lib.Util.ButtonColor("EditCanvas");
        }
        //private void Start()
        //{ }
        //void Update()
        //{ }
        public void ToolToggle(Toggle t)
        {
            switch (t.name)
            {
                case "Brush":
                    if (t.isOn) tool = EditorTool.Brush;
                    break;
                case "Eraser":
                    if (t.isOn) tool = EditorTool.Eraser;
                    break;
                case "Dropper":
                    if (t.isOn) tool = EditorTool.Dropper;
                    break;
            }
        }
        public void NameFieldChanged(TMP_InputField field)
        {
            currentLevel.Name = field.text;
        }
        public void SliderChanged(Slider slider)
        {
            if (slider.name == "Rows")
            {
                currentLevel.Rows = (int)slider.value;
            }
            else if (slider.name == "Cols")
            {
                currentLevel.Cols = (int)slider.value;
            }
            while (currentLevel.Blocks.Count < LevelUtil.TotalBlocks(currentLevel.Rows, currentLevel.Cols))
                currentLevel.Blocks.Enqueue(new HexBlock(0));
            ResetBoard();
            GenerateGrid(currentLevel, false);

        }
        public void LevelDropdown(TMP_Dropdown d)
        {
            //if (currentLevel != null)
            //    SaveLevel(); //Save before loading, needs checks to see if there is something to save (something loaded or new clicked)
            //if (int.TryParse(d.captionText.text, out int id))
            //    LoadLevel(id);
            //else
            //    Debug.Log("Error parsing level id to load");
        }

        public void ResetBoard()
        {
            foreach (GameObject g in blocks)
                UnityEngine.Object.Destroy(g);
            blocks.Clear();
        }


        public void NewLevel()
        {
            ResetBoard();
            currentLevel = new Level(StoreData.levelRef.Max + 1, editGrid);
            Debug.Log("Created lvl with id: " + currentLevel.LevelId);
            canvas.levelIdText.text = "Level " + currentLevel.LevelId;
            GenerateGrid(currentLevel, true);
            canvas.ResetSliders(currentLevel.Rows, currentLevel.Cols);

            SaveLevel();
            canvas.LoadLevelRefs();
            canvas.levelDropdown.value = FindLevelDropdownValue(currentLevel.LevelId);
            canvas.levelDropdown.RefreshShownValue();
        }

        public void CopyLevel()
        {
            currentLevel.LevelId = StoreData.levelRef.Max + 1;
            currentLevel.Name += " (copy)";
            Debug.Log("Copy to lvl with id: " + currentLevel.LevelId);
            canvas.levelIdText.text = "Level " + currentLevel.LevelId;
            canvas.nameField.text = currentLevel.Name;
            SaveLevel();
        }

        public void SaveLevel()
        {
            Queue<HexBlock> hexBlocks = new();
            foreach (GameObject g in blocks)
            {
                BlockHandler h = g.GetComponent<BlockHandler>();
                SpriteRenderer renderer = g.GetComponent<SpriteRenderer>();
                BlockEffect b = h.Effect;
                Color c = renderer.color;
                int hp = h.MaxHp;
                int score = h.ScorePoints;
                hexBlocks.Enqueue(new HexBlock(b, c, hp, score));
            }
            Level storeLevel = new(currentLevel.LevelId, currentLevel.Rows, currentLevel.Cols, hexBlocks);
            storeLevel.Name = currentLevel.Name;
            StoreData.SaveLevel(storeLevel);
        }
        public void LoadLevel()
        {
            ResetBoard();
            (_, currentLevel) = StoreData.LoadLevel(int.Parse(canvas.levelDropdown.captionText.text));
            if (currentLevel == null)
                Debug.Log("load: currentlevel is null");
            else
            {
                Debug.Log("load: currectlevel id: " + currentLevel.LevelId);
                canvas.levelIdText.text = "Level " + currentLevel.LevelId;
                canvas.nameField.text = currentLevel.Name;
                GenerateGrid(currentLevel, false);
                canvas.ResetSliders(currentLevel.Rows, currentLevel.Cols);
            }


        }
        //public void LoadLevel(int id)
        //{
        //    (_, currentLevel) = StoreData.LoadLevel(id);
        //    GenerateGrid(currentLevel, false);
        //    if (currentLevel == null)
        //        Debug.Log("load: currentlevel is null");
        //    else 
        //    {
        //        Debug.Log("load: currectlevel id: " + currentLevel.levelId);
        //        levelIdText.text = "Level " + currentLevel.levelId;
        //        nameField.text = currentLevel.name;
        //    }
        //}
        public void DropAll()
        {
            //PlayerPrefs.DeleteAll();
            PlayerPrefs.DeleteKey(StoreData.levelRefKey);
        }
        void EraseBlock(BlockHandler b)
        {
            b.GetComponent<SpriteRenderer>().color = Color.black;
            b.Effect = BlockEffect.X;
            b.MaxHp = 0;
            b.ScorePoints = 0;
        }
        void BrushBlock(BlockHandler b)
        {
            //b.GetComponent<SpriteRenderer>().color = LevelUtil.EncodedColor(canvas.colorDropdown.captionText.text);
            b.GetComponent<SpriteRenderer>().color = ColorUtil.ColorNameToNamedColor(canvas.colorDropdown.captionText.text);
            b.Effect = (BlockEffect)Enum.Parse(typeof(BlockEffect), canvas.effectDropdown.captionText.text);
            b.MaxHp = int.Parse(canvas.hpDropdown.captionText.text);

            if (int.TryParse(canvas.scoreField.text, out int newScore))
            {
                b.ScorePoints = newScore;
            }
            else
            {
                b.ScorePoints = 100;
                canvas.scoreField.text = "100";
            }
        }
        public void UpdateBlock(BlockHandler b)
        {
            switch (tool)
            {
                case EditorTool.Brush:
                    BrushBlock(b);
                    break;
                case EditorTool.Eraser:
                    if (b.Effect == BlockEffect.X)
                        BrushBlock(b);
                    else
                        EraseBlock(b);
                    break;
                case EditorTool.Dropper:
                    Debug.Log("dropper block " + b.Id);
                    canvas.scoreField.text = b.ScorePoints.ToString();
                    canvas.effectDropdown.value = FindEffectDropdownValue(b.Effect);
                    canvas.effectDropdown.RefreshShownValue();
                    canvas.hpDropdown.value = FindHpDropdownValue(b.MaxHp);
                    canvas.hpDropdown.RefreshShownValue();

                    Color c = b.GetComponent<SpriteRenderer>().color;
                    canvas.colorDropdown.value = FindColorDropdownValue(c);
                    canvas.colorDropdown.RefreshShownValue();
                    break;
            }
        }

        // The following 4 methods could be 1 generic one
        int FindLevelDropdownValue(int levelId)
        {
            int value = 0;
            foreach (TMP_Dropdown.OptionData o in canvas.levelDropdown.options)
            {
                if (o.text == levelId.ToString())
                    return value;
                else
                    value++;
            }
            return 0; // Value not found, set 0 as fallback
        }
        int FindHpDropdownValue(int MaxHp)
        {
            int value = 0;
            foreach (TMP_Dropdown.OptionData o in canvas.hpDropdown.options)
            {
                if (o.text == MaxHp.ToString())
                    return value;
                else
                    value++;
            }
            return 0; // Value not found, set 0 as fallback
        }
        int FindEffectDropdownValue(BlockEffect effect)
        {
            int value = 0;
            foreach (TMP_Dropdown.OptionData o in canvas.effectDropdown.options)
            {
                if (o.text == effect.ToString())
                    return value;
                else
                    value++;
            }
            return 0; // Value not found, set 0 as fallback
        }
        int FindColorDropdownValue(Color c)
        {
            //Debug.Log("Color string:|" + c.ToString() + "| StringToName:|" + ColorUtil.ColorStringToName(c.ToString()) + "| Option 0:|" + canvas.colorDropdown.options[0] + "|");
            //Debug.Log(ColorUtil.GetColorStrings());
            int value = 0;
            foreach (TMP_Dropdown.OptionData o in canvas.colorDropdown.options)
            {
                if (o.text == c.ToName())
                    return value;
                else
                    value++;
            }
            return 0; // Value not found, set 0 as fallback
        }

        private void GenerateGrid(Level lvl, bool emptyGrid)
        {
            Debug.Log("Build level");
            Queue<Vector2> positions = LevelUtil.CalculateBlockPositions(lvl.Rows, lvl.Cols, Magic.scale);
            Queue<HexBlock> buildBlocks = new Queue<HexBlock>(lvl.Blocks);
            int nextId = 0;
            //Debug.Assert(positions.Count == buildBlocks.Count, "Positions.Count did not match buildBlocks.Count");
            //Debug.Assert(positions.Count >= buildBlocks.Count, "Positions.Count < buildBlocks.Count, won't fit");
            while (positions.Count > 0)
            {
                HexBlock nextBlock = buildBlocks.Dequeue();
                GameObject newBlock = Instantiate(blockPF, positions.Dequeue(), Quaternion.identity, blocksGo.transform);
                blocks.Add(newBlock);
                BlockHandler handler = newBlock.GetComponent<BlockHandler>();
                handler.EditBoard = this;
                handler.Id = nextId++;
                handler.MaxHp = nextBlock.hp;
                handler.ScorePoints = nextBlock.score;
                handler.Effect = nextBlock.effect;
                newBlock.GetComponent<SpriteRenderer>().color = nextBlock.color;
            }
        }

        public void CompressLevel()
        {
            Stack<HexBlock> blockStack = new Stack<HexBlock>(currentLevel.Blocks);
            while (blockStack.Peek().effect == BlockEffect.X)
                _ = blockStack.Pop();
            int rows = currentLevel.Rows;
            int total = LevelUtil.TotalBlocks(currentLevel.Rows, currentLevel.Cols);
            int cRows = rows;
            int cTotal = total;
            while (cTotal >= blockStack.Count)
            {
                cTotal = LevelUtil.TotalBlocks(--cRows, currentLevel.Cols);
                Debug.Log("cRows:" + cRows + " cTotal:" + cTotal + " stackcount:" + blockStack.Count);
            }
            currentLevel.Rows = ++cRows;
            canvas.ResetSliders(currentLevel.Rows, currentLevel.Cols);
        }
    }
}