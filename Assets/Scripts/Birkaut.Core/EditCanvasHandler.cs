namespace Birkaut.Edit
{

    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using System.Collections.Generic;
    using Birkaut.Core;
    using Birkaut.MagicNumbers;
    using Birkaut.Lib;
    //using Birkaut.Data;
    using Birkaut.Storage;
    using Birkaut.Enums;



    public class EditCanvasHandler : MonoBehaviour
    {
        EditHandler board;

        // Inputs
        public Slider rowsSlider;
        public Slider colsSlider;
        public TMP_Text rowsSliderText;
        public TMP_Text colsSliderText;
        public TMP_Dropdown colorDropdown;
        public TMP_Dropdown levelDropdown;
        public TMP_Dropdown hpDropdown;
        public TMP_Dropdown effectDropdown;
        public Button resetButton;
        public Button exitButton;
        public Button loadButton;
        public Button loadRefsButton;  // Dev use
        public Button saveButton;
        public Button deleteButton;
        public Button copyButton;
        public Button dropButton;      // Dev use
        public Button compButton;      // Dev use
        public Toggle brushToggle;
        public Toggle eraserToggle;
        public Toggle dropperToggle;
        public TMP_InputField nameField;
        public TMP_InputField scoreField;
        public TMP_Text levelIdText;
        public GameObject selectThisFirst;


        private void Awake()
        {
            board = GameObject.Find("/EditBoard").GetComponent<EditHandler>();

            //rowsSlider = GameObject.Find("/EditCanvas/Slider/Rows").GetComponent<Slider>();
            //rowsSliderText = GameObject.Find("/EditCanvas/Slider/Rows/RowsSliderText").GetComponent<TMP_Text>();
            //colsSlider = GameObject.Find("/EditCanvas/Slider/Cols").GetComponent<Slider>();
            //colsSliderText = GameObject.Find("/EditCanvas/Slider/Cols/ColsSliderText").GetComponent<TMP_Text>();

            //colorDropdown = GameObject.Find("/EditCanvas/Dropdown/Color").GetComponent<TMP_Dropdown>();
            //levelDropdown = GameObject.Find("/EditCanvas/Dropdown/Level").GetComponent<TMP_Dropdown>();
            //hpDropdown = GameObject.Find("/EditCanvas/Dropdown/Hp").GetComponent<TMP_Dropdown>();
            //effectDropdown = GameObject.Find("/EditCanvas/Dropdown/Effect").GetComponent<TMP_Dropdown>();

            //resetButton = GameObject.Find("/EditCanvas/Button/Reset").GetComponent<Button>();
            //loadButton = GameObject.Find("/EditCanvas/Button/Load").GetComponent<Button>();
            //loadRefsButton = GameObject.Find("/EditCanvas/Button/LoadRef").GetComponent<Button>();
            //saveButton = GameObject.Find("/EditCanvas/Button/Save").GetComponent<Button>();
            //dropButton = GameObject.Find("/EditCanvas/Button/Drop").GetComponent<Button>();
            //copyButton = GameObject.Find("/EditCanvas/Button/Copy").GetComponent<Button>();
            //compButton = GameObject.Find("/EditCanvas/Button/Compress").GetComponent<Button>();

            //brushToggle = GameObject.Find("/EditCanvas/ToggleTool/Brush").GetComponent<Toggle>();
            //eraserToggle = GameObject.Find("/EditCanvas/ToggleTool/Eraser").GetComponent<Toggle>();
            //dropperToggle = GameObject.Find("/EditCanvas/ToggleTool/Dropper").GetComponent<Toggle>();

            //nameField = GameObject.Find("/EditCanvas/Field/LevelName").GetComponent<TMP_InputField>();
            //scoreField = GameObject.Find("/EditCanvas/Field/Score").GetComponent<TMP_InputField>();
            //levelIdText = GameObject.Find("/EditCanvas/Text/LevelId").GetComponent<TMP_Text>();
        }

        void Start()
        {
            selectThisFirst = loadButton.gameObject;
            StarfieldHandler.Instance.StarfieldOn(false);
            GameObject.Find("/Main Camera").GetComponent<Camera>().backgroundColor = Magic.bgColorEditor;

            LoadLevelRefs();
            PopulateColorDropdown();
            PopulateHpDropdown();
            PopulateEffectDropdown();

            resetButton.onClick.AddListener(board.NewLevel);
            dropButton.onClick.AddListener(board.DropAll);
            loadButton.onClick.AddListener(board.LoadLevel);
            loadRefsButton.onClick.AddListener(LoadLevelRefs);
            saveButton.onClick.AddListener(board.SaveLevel);
            exitButton.onClick.AddListener(Exit);
            copyButton.onClick.AddListener(board.CopyLevel);
            compButton.onClick.AddListener(board.CompressLevel);

            levelDropdown.onValueChanged.AddListener(delegate
            {
                board.LevelDropdown(levelDropdown);
            });

            brushToggle.onValueChanged.AddListener(delegate
            {
                board.ToolToggle(brushToggle);
            });
            eraserToggle.onValueChanged.AddListener(delegate
            {
                board.ToolToggle(eraserToggle);
            });
            dropperToggle.onValueChanged.AddListener(delegate
            {
                board.ToolToggle(dropperToggle);
            });

            nameField.onValueChanged.AddListener(delegate
            {
                board.NameFieldChanged(nameField);
            });

            rowsSlider.onValueChanged.AddListener(delegate
            {
                board.SliderChanged(rowsSlider);
            });
            colsSlider.onValueChanged.AddListener(delegate
            {
                board.SliderChanged(colsSlider);
            });

        }

        void Update()
        {
            rowsSliderText.text = "Rows " + rowsSlider.value;
            colsSliderText.text = "Cols " + colsSlider.value;
        }
        private void Exit()
        {
            GameManager.Instance.SwitchState(State.Menu, 0f);
        }
        internal void ResetSliders(int rows, int cols)
        {
            rowsSlider.value = rows;
            colsSlider.value = cols;
        }

        internal void LoadLevelRefs()
        {
            StoreData.LoadLevelRef();
            PopulateLevelDropdown();
        }

        private void PopulateColorDropdown()
        {
            List<TMP_Dropdown.OptionData> options = new();
            foreach (string s in System.Enum.GetNames(typeof(ColorUtil.ColorName)))
                //if (s != "yellowNice" && s != "gray" && s)
                options.Add(new TMP_Dropdown.OptionData(s));
            colorDropdown.AddOptions(options);


        }

        private void PopulateEffectDropdown()
        {
            List<TMP_Dropdown.OptionData> options = new();
            foreach (string be in System.Enum.GetNames(typeof(BlockEffect)))
            {
                if (be != "X" && be != "Normal2" && be != "Normal3") // Don't add empty type to dropdown, nor "normal2/3" (storage use only)
                    options.Add(new TMP_Dropdown.OptionData(be));
            }
            effectDropdown.AddOptions(options);
        }

        private void PopulateHpDropdown()
        {
            List<TMP_Dropdown.OptionData> options = new(Magic.maxBlockHp);
            for (int i = 1; i <= Magic.maxBlockHp; i++)
            {
                options.Add(new TMP_Dropdown.OptionData(i.ToString()));
            }
            hpDropdown.AddOptions(options);
        }

        private void PopulateLevelDropdown()
        {
            levelDropdown.ClearOptions();
            List<TMP_Dropdown.OptionData> options = new();
            foreach (int id in StoreData.levelRef)
            {
                options.Add(new TMP_Dropdown.OptionData(id.ToString()));
                Debug.Log("added " + id + " to levelids to be added to dropdown");
            }
            levelDropdown.AddOptions(options);
        }

    }
}