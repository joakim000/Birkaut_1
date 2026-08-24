namespace Birkaut.MagicNumbers

{

    using System.Collections.Generic;
    using UnityEngine;
    //using Birkaut.Data;
    using Birkaut.Enums;

    //public struct WallData
    //{
    //    float posNS;
    //    float posEW;
    //    float scaleNS;
    //    float scaleEW;
    //    float thickness;
    //    public WallData(float posNS, float posEW, float scaleNS, float scaleEW)
    //    {
    //        this.posNS = posNS;
    //        this.posEW = posEW;
    //        this.scaleNS = scaleNS;
    //        this.scaleEW = scaleEW;
    //        this.thickness = 0.2f;
    //    }
    //    public void SetWalls(GameObject walls)
    //    {
    //        walls.transform.Find("WallN").position = new Vector3(0, posNS, 0);
    //        walls.transform.Find("WallN").localScale = new Vector3(scaleNS, thickness, 1);

    //        walls.transform.Find("WallS").position = new Vector3(0, -posNS, 0);
    //        walls.transform.Find("WallS").localScale = new Vector3(scaleNS, thickness, 1);

    //        walls.transform.Find("WallE").position = new Vector3(posEW, 0, 0);
    //        walls.transform.Find("WallE").localScale = new Vector3(thickness, scaleEW, 1);

    //        walls.transform.Find("WallW").position = new Vector3(-posEW, 0, 0);
    //        walls.transform.Find("WallW").localScale = new Vector3(thickness, scaleEW, 1);
    //    }
    //}

    public static class Magic
    {
        public static bool testing = false;

        /// Game
        public static float boardSize = 16f;
        public static float tries = 3f;
        public static bool cheaterWalls = false;
        public static bool cannonForAll = false;
        public static int lowestPlacementForInitials = 10;

        /// Walls
        public static bool squarePlayArea = true;
        public static float wallThickness = 0.2f;
        //public static WallData rectangleWalls = new WallData(11.9f, 21.25f, 42.8f, 24f);
        //public static WallData squareWalls = new WallData(11.9f, 12.1f, 24.45f, 24f);

        /// Colors
        public static Color bgColor = Color.black;
        public static Color bgColorEditor = Color.gray2;
        public static Color batColor = Color.ghostWhite;
        public static Color batColorCannon = Color.gold;
        public static Color ballColor = Color.softRed;
        public static Color splashBallColor = Color.gold;
        public static Color wallColor = Color.white;
        public static Color obColor = Color.softRed;

        /// Bounce force
        public static float wallReflectMult = 0.2f;  // Multiplier
        public static float blockReflectMult = 0f; // Multiplier
        public static float batReflectMult = 0.3f;   // Multiplier
        public static float wallAddForce = 1f;  // Added force
        public static float blockAddForce = 1f; // Added force
        public static float batAddForce = 3f;   // Added force

        /// Cannon & flash
        public static float shotPower = 50f;

        /// Bat and ball position
        //public static float batCardinalNS =  11.33f; // Higher number => closer to wall
        //public static float batCardinalEW =  20.7f; // Higher number => closer to wall
        public static float batWallOffset = 0.49f; // Lower number => closer to wall
        public static float batBallOffset = 0.35f;   // Lower number => closer to bat

        /// Bat movement
        public static bool physicsMouse = false;
        public static bool physicsPad = true;
        public static bool physicsKeyb = true;
        public static float batMass = 100f;
        public static float batLinearMaxSpeed = 120f;
        public static float batLinearMaxForce = 16000f;
        public static float batLinearDampMin = 0.1f;
        public static float batLinearDampMax = 5f;
        public static bool batRot = false;
        public static float batAngularMaxSpeed = 120f;            // unused
        public static float batAngularMaxForce = 16000f;          // unused
        public static float batAngularDampMin = 2f;           // unused
        public static float batAngularDampMax = 4f;           // unused

        /// Ball size
        public static float ballNormalScale = 0.4f;
        public static float ballBigScale = 2.0f;
        /// Ball movement 
        public static float ballMass = 1f;
        public static float launchImpulse = 10f;           // Force value
        public static float ballHardMinSpeedStart = 5f;
        public static float ballHardMinSpeedEnd = 15f;                  // unused
        public static float ballHardMinIncrease = 0.01f;  // Speed / bounce
        public static float ballHardMaxSpeedStart = 6f;
        public static float ballHardMaxSpeedEnd = 40f;                // unused
        public static float ballHardMaxIncrease = 0.01f;  // Speed / bounce
        public static float ballLinearMaxSpeed = 50f;                 // unused
        public static float ballLinearDampMin = 0.001f;                 // activate
        public static float ballLinearDampMax = 1f;                   // unused
        public static float ballAngularMaxSpeed = 50f;                // unused
        public static float ballAngularDampMin = 10f;                   // activate
        public static float ballAngularDampMax = 10f;                 // unused

        /// Ball unlock
        public static int lockTimeout = 20; // Detect when locked on axis for 0.2s
        public static float unlockImpulse = 5f; // Force value

        /// Effect duration
        public static float effectBigDuration = 8f;
        public static float effectTinyDuration = 4f;
        public static float effectStickyDuration = 12f;
        public static float effectMagnetDuration = 12f;
        public static float effectPenetratorDuration = 5f;
        public static float effectBigballDuration = 8f;
        public static int effectCannonShots = 8;

        /// Editor
        public static int maxBlockHp = 3;
        //public static AutoLevel editGrid = new("", 27, 25, 1f);         // Max size 27,45

        /// Board generation 
        public static float scale = 1f;
        public static float blockSize = 1f;
        public static float colDistance = 0.9f;
        public static float rowDistance = 0.78f;
        public static float generateDelay = 0.001f;

        /// Default block-settings
        //public static Dictionary<BlockEffect, EffectData> effectDefaults = new();
        //public static void EffectDefaults()
        //{
        //    effectDefaults = new();
        //    // effectDefaults.Add(BlockEffect., new EffectData(2, 1, , Color.));
        //    effectDefaults.Add(BlockEffect.Normal, new EffectData(0, 1, 111, Color.cornflowerBlue));
        //    effectDefaults.Add(BlockEffect.Normal2, new EffectData(10, 2, 222, Color.cadetBlue));
        //    effectDefaults.Add(BlockEffect.Normal3, new EffectData(5, 3, 333, Color.dodgerBlue));
        //    effectDefaults.Add(BlockEffect.Unbreakable, new EffectData(4, 0, 1, Color.darkGoldenRod));
        //    effectDefaults.Add(BlockEffect.Tinybat, new EffectData(2, 1, 998, Color.lawnGreen));
        //    effectDefaults.Add(BlockEffect.OneUp, new EffectData(3, 1, 8, Color.orange));
        //    effectDefaults.Add(BlockEffect.Flash, new EffectData(7, 1, 16, Color.firebrick));
        //    effectDefaults.Add(BlockEffect.Cannon, new EffectData(10, 1, 112, Color.gold));
        //    effectDefaults.Add(BlockEffect.Bigbat, new EffectData(4, 1, 205, Color.forestGreen));
        //    effectDefaults.Add(BlockEffect.Magnet, new EffectData(2, 1, 703, Color.floralWhite));
        //    effectDefaults.Add(BlockEffect.Sticky, new EffectData(25, 1, 56, Color.saddleBrown));
        //    effectDefaults.Add(BlockEffect.Multiball, new EffectData(2, 1, 12, Color.deepPink));
        //    effectDefaults.Add(BlockEffect.Penetrator, new EffectData(1, 1, 37, Color.purple)); //1
        //    effectDefaults.Add(BlockEffect.Bigball, new EffectData(4, 1, 302, Color.honeydew)); //4
        //}

        // Old autolevels, new i Campaign
        //public static AutoLevel lvl1 = new("C1 L1", 5, 5, 0.2f, effectDefaults);
        //public static AutoLevel lvl2 = new("C1 L2", 11, 17, 0.3f, effectDefaults);
        //public static AutoLevel lvl3 = new("C1 L3", 13, 23, 0.2f, effectDefaults);
        //public static AutoLevel lvl4 = new("C1 L4", 21, 31, 0.15f, effectDefaults);


    }

}