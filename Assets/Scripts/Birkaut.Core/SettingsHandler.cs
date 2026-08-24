
using UnityEngine;
using UnityEngine.UI;
using TMPro;
//using System;
using Birkaut.MagicNumbers;
using Birkaut.Core;
using Birkaut.Lib;
using Birkaut.Enums;

namespace Birkaut.Settings
{
    public class SettingsHandler : MonoBehaviour
    {
        public Toggle boardWallsToggle;
        public Toggle boardCannonToggle;
        public Toggle batMouseToggle;
        public Toggle batPadToggle;
        public Toggle batKeybToggle;
        public Toggle batRotateToggle;

        //Board
        public TMP_InputField wallColorField;
        public TMP_InputField obColorField;
        public TMP_InputField genDelayField;
        public TMP_InputField triesField;

        // Ball
        public TMP_InputField ballColorField;
        public TMP_InputField ballSizeField;
        public TMP_InputField ballBigField;
        public TMP_InputField ballMassField;
        public TMP_InputField ballHardMinStartField;
        public TMP_InputField ballHardMinEndField;
        public TMP_InputField ballHardMinIncreaseField;
        public TMP_InputField ballHardMaxStartField;
        public TMP_InputField ballHardMaxEndField;
        public TMP_InputField ballHardMaxIncreaseField;
        // Ball linear
        public TMP_InputField ballLinearMaxSpeedField;
        public TMP_InputField ballLinearDampMinField;
        public TMP_InputField ballLinearDampMaxField;
        // Ball angular
        public TMP_InputField ballAngularMaxSpeedField;
        public TMP_InputField ballAngularDampMinField;
        public TMP_InputField ballAngularDampMaxField;
        // Ball collide
        public TMP_InputField batForceField;
        public TMP_InputField batMultField;
        public TMP_InputField blockForceField;
        public TMP_InputField blockMultField;
        public TMP_InputField wallForceField;
        public TMP_InputField wallMultField;

        // Bat
        public TMP_InputField batMassField;
        // Bat linear
        public TMP_InputField batLinearMaxSpeedField;
        public TMP_InputField batLinearMaxForceField;
        public TMP_InputField batLinearDampMinField;
        public TMP_InputField batLinearDampMaxField;
        // Bat angular        
        public TMP_InputField batAngularMaxSpeedField;
        public TMP_InputField batAngularMaxForceField;
        public TMP_InputField batAngularDampMinField;
        public TMP_InputField batAngularDampMaxField;

        public Button saveButton;
        public Button revertButton;
        public GameObject selectThisFirst;


        void Start()
        {
            //GetPrefs();
            FillFields();
            AddListeners();
            Lib.Util.ButtonColor("Canvas");
            selectThisFirst = saveButton.gameObject;
        }
        private void Save()
        {
            SavePrefs();
            PlayerPrefs.Save();
            GetPrefs();
            GameManager.Instance.SwitchState(State.Menu, 0);
        }
        private void Revert()
        {
            //GetPrefs();
            GameManager.Instance.SwitchState(State.Menu, 0);
        }

        private void AddListeners()
        {
            saveButton.onClick.AddListener(Save);
            revertButton.onClick.AddListener(Revert);
        }

        private static void GetPrefIfExist(ref bool prefVar, string name)
        {
            if (PlayerPrefs.HasKey(name)) prefVar = PlayerPrefs.GetInt(name) == 1;
        }
        private static void GetPrefIfExist(ref float prefVar, string name)
        {
            if (PlayerPrefs.HasKey(name)) prefVar = PlayerPrefs.GetFloat(name);
        }
        private static void GetPrefIfExist(ref Color prefVar, string name)
        {
            if (PlayerPrefs.HasKey(name)) prefVar = ColorUtil.ColorNameToNamedColor(PlayerPrefs.GetString(name));
        }
        private void SetPref(ref bool prefVar, string name, Toggle toggle)
        {
            prefVar = toggle.isOn;
            PlayerPrefs.SetInt(name, toggle.isOn ? 1 : 0);
        }
        private void SetPref(ref float prefVar, string name, TMP_InputField field)
        {
            if (float.TryParse(field.text, out float p))
            {
                prefVar = p;
                PlayerPrefs.SetFloat(name, p);
            }
        }
        private void SetPref(ref Color prefVar, string name, TMP_InputField field)
        {
            Color c = ColorUtil.ColorNameToNamedColor(field.text);
            if (c != Color.clear)
            {
                prefVar = c;
                PlayerPrefs.SetString(name, field.text);
            }
        }
        public static void GetPrefs()
        {
            /// Color
            GetPrefIfExist(ref Magic.wallColor, nameof(Magic.wallColor));
            GetPrefIfExist(ref Magic.obColor, nameof(Magic.obColor));
            GetPrefIfExist(ref Magic.ballColor, nameof(Magic.ballColor));
            /// Generate / game
            GetPrefIfExist(ref Magic.generateDelay, nameof(Magic.generateDelay));
            GetPrefIfExist(ref Magic.tries, nameof(Magic.tries));
            /// Ball size / mass
            GetPrefIfExist(ref Magic.ballNormalScale, nameof(Magic.ballNormalScale));
            GetPrefIfExist(ref Magic.ballBigScale, nameof(Magic.ballBigScale));
            GetPrefIfExist(ref Magic.ballMass, nameof(Magic.ballMass));
            /// Ball min speed
            GetPrefIfExist(ref Magic.ballHardMinSpeedStart, nameof(Magic.ballHardMinSpeedStart));
            GetPrefIfExist(ref Magic.ballHardMinSpeedEnd, nameof(Magic.ballHardMinSpeedEnd));
            GetPrefIfExist(ref Magic.ballHardMinIncrease, nameof(Magic.ballHardMinIncrease));
            /// Ball max speed
            GetPrefIfExist(ref Magic.ballHardMaxSpeedStart, nameof(Magic.ballHardMaxSpeedStart));
            GetPrefIfExist(ref Magic.ballHardMaxSpeedEnd, nameof(Magic.ballHardMaxSpeedEnd));
            GetPrefIfExist(ref Magic.ballHardMaxIncrease, nameof(Magic.ballHardMaxIncrease));
            /// Ball linear damping
            GetPrefIfExist(ref Magic.ballLinearMaxSpeed, nameof(Magic.ballLinearMaxSpeed));
            GetPrefIfExist(ref Magic.ballLinearDampMin, nameof(Magic.ballLinearDampMin));
            GetPrefIfExist(ref Magic.ballLinearDampMax, nameof(Magic.ballLinearDampMax));
            /// Ball Angular damping
            GetPrefIfExist(ref Magic.ballAngularMaxSpeed, nameof(Magic.ballAngularMaxSpeed));
            GetPrefIfExist(ref Magic.ballAngularDampMin, nameof(Magic.ballAngularDampMin));
            GetPrefIfExist(ref Magic.ballAngularDampMax, nameof(Magic.ballAngularDampMax));
            /// Collision
            GetPrefIfExist(ref Magic.batAddForce, nameof(Magic.batAddForce));
            GetPrefIfExist(ref Magic.batReflectMult, nameof(Magic.batReflectMult));
            GetPrefIfExist(ref Magic.blockAddForce, nameof(Magic.blockAddForce));
            GetPrefIfExist(ref Magic.blockReflectMult, nameof(Magic.blockReflectMult));
            GetPrefIfExist(ref Magic.wallAddForce, nameof(Magic.wallAddForce));
            GetPrefIfExist(ref Magic.wallReflectMult, nameof(Magic.wallReflectMult));
            /// Bat
            GetPrefIfExist(ref Magic.batMass, nameof(Magic.batMass));
            /// Bat Linear motion
            GetPrefIfExist(ref Magic.batLinearMaxSpeed, nameof(Magic.batLinearMaxSpeed));
            GetPrefIfExist(ref Magic.batLinearMaxForce, nameof(Magic.batLinearMaxForce));
            GetPrefIfExist(ref Magic.batLinearDampMin, nameof(Magic.batLinearDampMin));
            GetPrefIfExist(ref Magic.batLinearDampMax, nameof(Magic.batLinearDampMax));
            /// Bat Angular motion
            GetPrefIfExist(ref Magic.batAngularMaxSpeed, nameof(Magic.batAngularMaxSpeed));
            GetPrefIfExist(ref Magic.batAngularMaxForce, nameof(Magic.batAngularMaxForce));
            GetPrefIfExist(ref Magic.batAngularDampMin, nameof(Magic.batAngularDampMin));
            GetPrefIfExist(ref Magic.batAngularDampMax, nameof(Magic.batAngularDampMax));
            /// Toggles
            GetPrefIfExist(ref Magic.cheaterWalls, nameof(Magic.cheaterWalls));
            GetPrefIfExist(ref Magic.cannonForAll, nameof(Magic.cannonForAll));
            GetPrefIfExist(ref Magic.physicsMouse, nameof(Magic.physicsMouse));
            GetPrefIfExist(ref Magic.physicsPad, nameof(Magic.physicsPad));
            GetPrefIfExist(ref Magic.physicsKeyb, nameof(Magic.physicsKeyb));
            GetPrefIfExist(ref Magic.batRot, nameof(Magic.batRot));
        }

        private void FillFields()
        {
            /// Color
            wallColorField.text = Magic.wallColor.ToName();
            obColorField.text = Magic.obColor.ToName(); ;
            ballColorField.text = Magic.ballColor.ToName();
            /// Generate / game
            genDelayField.text = Magic.generateDelay.ToString();
            triesField.text = Magic.tries.ToString();
            /// Ball size / mass
            ballSizeField.text = Magic.ballNormalScale.ToString();
            ballBigField.text = Magic.ballBigScale.ToString();
            ballMassField.text = Magic.ballMass.ToString();
            /// Ball min speed
            ballHardMinStartField.text = Magic.ballHardMinSpeedStart.ToString();
            ballHardMinEndField.text = Magic.ballHardMinSpeedEnd.ToString();
            ballHardMinIncreaseField.text = Magic.ballHardMinIncrease.ToString();
            /// Ball max speed
            ballHardMaxStartField.text = Magic.ballHardMaxSpeedStart.ToString();
            ballHardMaxEndField.text = Magic.ballHardMaxSpeedEnd.ToString();
            ballHardMaxIncreaseField.text = Magic.ballHardMaxIncrease.ToString();
            /// Ball linear damping
            ballLinearMaxSpeedField.text = Magic.ballLinearMaxSpeed.ToString();
            ballLinearDampMinField.text = Magic.ballLinearDampMin.ToString();
            ballLinearDampMaxField.text = Magic.ballLinearDampMax.ToString();
            /// Ball angular damping
            ballAngularMaxSpeedField.text = Magic.ballAngularMaxSpeed.ToString();
            ballAngularDampMinField.text = Magic.ballAngularDampMin.ToString();
            ballAngularDampMaxField.text = Magic.ballAngularDampMax.ToString();
            /// Collision
            batForceField.text = Magic.batAddForce.ToString();
            batMultField.text = Magic.batReflectMult.ToString();
            blockForceField.text = Magic.blockAddForce.ToString();
            blockMultField.text = Magic.blockReflectMult.ToString();
            wallForceField.text = Magic.wallAddForce.ToString();
            wallMultField.text = Magic.wallReflectMult.ToString();
            /// Bat
            batMassField.text = Magic.batMass.ToString();
            /// Bat linear motion
            batLinearMaxSpeedField.text = Magic.batLinearMaxSpeed.ToString();
            batLinearMaxForceField.text = Magic.batLinearMaxForce.ToString();
            batLinearDampMinField.text = Magic.batLinearDampMin.ToString();
            batLinearDampMaxField.text = Magic.batLinearDampMax.ToString();
            /// Bat angular motion
            batAngularMaxSpeedField.text = Magic.batAngularMaxSpeed.ToString();
            batAngularMaxForceField.text = Magic.batAngularMaxForce.ToString();
            batAngularDampMinField.text = Magic.batAngularDampMin.ToString();
            batAngularDampMaxField.text = Magic.batAngularDampMax.ToString();
            /// Toggles
            boardWallsToggle.isOn = Magic.cheaterWalls;
            boardCannonToggle.isOn = Magic.cannonForAll;
            batMouseToggle.isOn = Magic.physicsMouse;
            batPadToggle.isOn = Magic.physicsPad;
            batKeybToggle.isOn = Magic.physicsKeyb;
            batRotateToggle.isOn = Magic.batRot;
        }

        private void SavePrefs()
        {
            /// Color 
            SetPref(ref Magic.wallColor, nameof(Magic.wallColor), wallColorField);
            SetPref(ref Magic.obColor, nameof(Magic.obColor), obColorField);
            SetPref(ref Magic.ballColor, nameof(Magic.ballColor), ballColorField);
            /// Generate / games
            SetPref(ref Magic.generateDelay, nameof(Magic.generateDelay), genDelayField);
            SetPref(ref Magic.tries, nameof(Magic.tries), triesField);
            /// Ball size / mass
            SetPref(ref Magic.ballNormalScale, nameof(Magic.ballNormalScale), ballSizeField);
            SetPref(ref Magic.ballBigScale, nameof(Magic.ballBigScale), ballBigField);
            SetPref(ref Magic.ballMass, nameof(Magic.ballMass), ballMassField);
            /// Ball min speed
            SetPref(ref Magic.ballHardMinSpeedStart, nameof(Magic.ballHardMinSpeedStart), ballHardMinStartField);
            SetPref(ref Magic.ballHardMinSpeedEnd, nameof(Magic.ballHardMinSpeedEnd), ballHardMinEndField);
            SetPref(ref Magic.ballHardMaxIncrease, nameof(Magic.ballHardMaxIncrease), ballHardMinIncreaseField);
            /// Ball max speed
            SetPref(ref Magic.ballHardMaxSpeedStart, nameof(Magic.ballHardMaxSpeedStart), ballHardMaxStartField);
            SetPref(ref Magic.ballHardMaxSpeedEnd, nameof(Magic.ballHardMaxSpeedEnd), ballHardMaxEndField);
            SetPref(ref Magic.ballHardMaxIncrease, nameof(Magic.ballHardMaxIncrease), ballHardMaxIncreaseField);
            /// Ball linear damp
            SetPref(ref Magic.ballMass, nameof(Magic.ballMass), ballLinearMaxSpeedField);
            SetPref(ref Magic.ballLinearDampMin, nameof(Magic.ballLinearDampMin), ballLinearDampMinField);
            SetPref(ref Magic.ballLinearDampMax, nameof(Magic.ballLinearDampMax), ballLinearDampMaxField);
            /// Ball angular damp
            SetPref(ref Magic.ballAngularMaxSpeed, nameof(Magic.ballAngularMaxSpeed), ballAngularMaxSpeedField);
            SetPref(ref Magic.ballAngularDampMin, nameof(Magic.ballAngularDampMin), ballAngularDampMinField);
            SetPref(ref Magic.ballAngularDampMax, nameof(Magic.ballAngularDampMax), ballAngularDampMaxField);
            /// Collision
            SetPref(ref Magic.batAddForce, nameof(Magic.batAddForce), batForceField);
            SetPref(ref Magic.batReflectMult, nameof(Magic.batReflectMult), batMultField);
            SetPref(ref Magic.blockAddForce, nameof(Magic.blockAddForce), blockForceField);
            SetPref(ref Magic.blockReflectMult, nameof(Magic.blockReflectMult), blockMultField);
            SetPref(ref Magic.wallAddForce, nameof(Magic.wallAddForce), wallForceField);
            SetPref(ref Magic.wallReflectMult, nameof(Magic.wallReflectMult), wallMultField);
            ///  Bat
            SetPref(ref Magic.batMass, nameof(Magic.batMass), batMassField);
            /// Bat linear
            SetPref(ref Magic.batLinearMaxSpeed, nameof(Magic.batLinearMaxSpeed), batLinearMaxSpeedField);
            SetPref(ref Magic.batLinearMaxForce, nameof(Magic.batLinearMaxForce), batLinearMaxForceField);
            SetPref(ref Magic.batLinearDampMin, nameof(Magic.batLinearDampMin), batLinearDampMinField);
            SetPref(ref Magic.batLinearDampMax, nameof(Magic.batLinearDampMax), batLinearDampMaxField);
            /// Bat angular
            SetPref(ref Magic.batAngularMaxSpeed, nameof(Magic.ballMass), batAngularMaxSpeedField);
            SetPref(ref Magic.batAngularMaxForce, nameof(Magic.ballMass), batAngularMaxForceField);
            SetPref(ref Magic.batAngularDampMin, nameof(Magic.ballMass), batAngularDampMinField);
            SetPref(ref Magic.batAngularDampMax, nameof(Magic.ballMass), batAngularDampMaxField);
            /// Toggles
            SetPref(ref Magic.cheaterWalls, nameof(Magic.cheaterWalls), boardWallsToggle);
            SetPref(ref Magic.cannonForAll, nameof(Magic.cannonForAll), boardCannonToggle);
            SetPref(ref Magic.physicsMouse, nameof(Magic.physicsMouse), batMouseToggle);
            SetPref(ref Magic.physicsPad, nameof(Magic.physicsPad), batPadToggle);
            SetPref(ref Magic.physicsKeyb, nameof(Magic.physicsKeyb), batKeybToggle);
            SetPref(ref Magic.batRot, nameof(Magic.batRot), batRotateToggle);
        }

        //private static void GetPrefIfExist<T>(ref T prefVar)
        //{
        //    if (typeof(T).Equals(typeof(bool)))
        //    {
        //        if (PlayerPrefs.HasKey(nameof(prefVar)))
        //            prefVar = (T)Convert.ChangeType(PlayerPrefs.GetInt(nameof(prefVar)) == 1 ? true : false, typeof(T));
        //    }
        //    else if (typeof(T).Equals(typeof(Color)))
        //    {
        //        if (PlayerPrefs.HasKey(nameof(prefVar)))
        //            prefVar = (T)Convert.ChangeType(ColorUtil.ColorNameToNamedColor(PlayerPrefs.GetString(nameof(prefVar))), typeof(T));
        //    }
        //    else if (typeof(T).Equals(typeof(float))) 
        //    {
        //        if (PlayerPrefs.HasKey(nameof(prefVar)))
        //            prefVar = (T)Convert.ChangeType(PlayerPrefs.GetFloat(nameof(prefVar)), typeof(T));
        //    }
        //}

    }
}