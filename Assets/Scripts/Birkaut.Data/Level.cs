namespace Birkaut.Data
{

    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using Birkaut.Enums;

    public readonly struct EffectData
    {
        public EffectData(int chance, int hp, int score, Color color)
        {
            this.chance = chance;
            this.hp = hp;
            this.score = score;
            this.color = color;
        }
        public int chance { get; }
        public int hp { get; }
        public int score { get; }
        public Color color { get; }

        public static Dictionary<BlockEffect, EffectData> effectDefaults = new();
        public static void EffectDefaults()
        {
            effectDefaults = new();
            // effectDefaults.Add(BlockEffect., new EffectData(2, 1, , Color.));
            effectDefaults.Add(BlockEffect.Normal, new EffectData(0, 1, 111, Color.cornflowerBlue));
            effectDefaults.Add(BlockEffect.Normal2, new EffectData(10, 2, 222, Color.cadetBlue));
            effectDefaults.Add(BlockEffect.Normal3, new EffectData(5, 3, 333, Color.dodgerBlue));
            effectDefaults.Add(BlockEffect.Unbreakable, new EffectData(2, 0, 1, Color.darkGoldenRod));
            effectDefaults.Add(BlockEffect.Tinybat, new EffectData(2, 1, 998, Color.lawnGreen));
            effectDefaults.Add(BlockEffect.OneUp, new EffectData(3, 1, 8, Color.orange));
            effectDefaults.Add(BlockEffect.Flash, new EffectData(4, 1, 16, Color.firebrick));
            effectDefaults.Add(BlockEffect.Cannon, new EffectData(7, 1, 112, Color.gold));
            effectDefaults.Add(BlockEffect.Bigbat, new EffectData(27, 1, 205, Color.forestGreen));
            effectDefaults.Add(BlockEffect.Magnet, new EffectData(2, 1, 703, Color.floralWhite));
            effectDefaults.Add(BlockEffect.Sticky, new EffectData(1, 1, 56, Color.saddleBrown));
            effectDefaults.Add(BlockEffect.Multiball, new EffectData(2, 1, 12, Color.deepPink));
            effectDefaults.Add(BlockEffect.Penetrator, new EffectData(1, 1, 37, Color.purple)); //1
            effectDefaults.Add(BlockEffect.Bigball, new EffectData(4, 1, 302, Color.honeydew)); //4
        }
    }

    interface ILevel
    {
        string Name { get; }
        Level GetLevel();
    }
    public class AutoLevel : ILevel
    {
        public AutoLevel(string name, int rows, int cols, float voids, Dictionary<BlockEffect, EffectData> effects)
        {
            this.Name = name;
            this.Cols = cols;
            this.Rows = rows;
            this.Voids = voids;
            this.Effects = effects;
        }
        public AutoLevel(string name, int rows, int cols, float voids)
        {
            this.Name = name;
            this.Cols = cols;
            this.Rows = rows;
            this.Voids = voids;
            Effects = new();
        }
        public string Name { get; }
        public int Cols { get; }
        public int Rows { get; }
        public float Voids { get; }
        public Dictionary<BlockEffect, EffectData> Effects { get; }
        public Level GetLevel() { return new Level(this); }
    }

    public class Level : ILevel
    {
        public int LevelId { get; set; }
        public string Name { get; set; }
        public int Cols { get; set; }
        public int Rows { get; set; }
        //public float Voids { get; set; }
        public Queue<HexBlock> Blocks { get; set; }

        //public string ToXml() { }

        public Level GetLevel() { return this; }

        public Level(AutoLevel autoLevel)
        {
            //LevelId = id;
            //Name = "Autolevel " + id;
            Name = autoLevel.Name;
            Rows = autoLevel.Rows;
            Cols = autoLevel.Cols;
            //Voids = autoLevel.Voids;
            int totalBlocks = LevelUtil.TotalBlocks(Rows, Cols);
            Blocks = new(totalBlocks);

            for (int i = 0; i < totalBlocks; i++)
            {
                if (UnityEngine.Random.Range(0f, 1f) < autoLevel.Voids)
                    Blocks.Enqueue(new HexBlock(0));        // add voidblock
                else
                    //blocks.Enqueue(new HexBlock(true));     // add generated block
                    Blocks.Enqueue(new HexBlock(EffectData.effectDefaults));     // add generated block
            }
        }
        public Level(int levelId, AutoLevel autoLevel)
        {
            LevelId = levelId;
            Name = autoLevel.Name == null ? "Autolevel " + levelId : autoLevel.Name;
            Rows = autoLevel.Rows;
            Cols = autoLevel.Cols;
            //Voids = autoLevel.Voids;
            int totalBlocks = LevelUtil.TotalBlocks(Rows, Cols);
            Blocks = new(totalBlocks);

            for (int i = 0; i < totalBlocks; i++)
            {
                if (UnityEngine.Random.Range(0f, 1f) < autoLevel.Voids)
                    Blocks.Enqueue(new HexBlock(0));        // add voidblock
                else
                    //blocks.Enqueue(new HexBlock(true));     // add generated block
                    Blocks.Enqueue(new HexBlock(EffectData.effectDefaults));     // add generated block
            }
        }
       
        public Level(int id, int rows, int cols, Queue<HexBlock> blocks)
        {
            LevelId = id;
            Name = "Level " + id;
            Rows = rows;
            Cols = cols;
            Blocks = new Queue<HexBlock>(blocks);
        }

        /// Level as string, separator ":"
        /// Data        
        /// LevelID		
        /// Rows		
        /// Cols		
        /// [Block]      
        ///	    Type	
        ///     Color   
        ///     Hp		
        ///     Score	

        public Level(string encodedLevel)
        {
            Debug.Log("Decode level: |" + encodedLevel + "|");
            //Voids = 0;
            //string[] s = encodedLevel.Split(':', StringSplitOptions.RemoveEmptyEntries);
            string[] s = encodedLevel.Split(':'); // With compact encoding of void-blocks there are now empty entries
            LevelId = int.Parse(s[0]);
            Name = s[1];
            Rows = int.Parse(s[2]);
            Cols = int.Parse(s[3]);
            Blocks = new();
            for (int i = 4; i < s.Length; i += 4)
            {
                BlockEffect b = (BlockEffect)Enum.Parse(typeof(BlockEffect), s[i]);
                if (b == BlockEffect.X)
                {
                    Blocks.Enqueue(new HexBlock(b, Color.black, 0, 0));
                }
                else
                {
                    Color c = LevelUtil.ColorFromString(s[i + 1]);
                    int hp = int.Parse(s[i + 2]);
                    int score = int.Parse(s[i + 3]);
                    Blocks.Enqueue(new HexBlock(b, c, hp, score));
                }
            }
        }

        public string Encode()
        {
            string r = LevelId.ToString() + ":";
            r += Name + ":";
            r += Rows.ToString() + ":";
            r += Cols.ToString() + ":";
            Queue<HexBlock> blocksToEncode = Blocks;
            while (blocksToEncode.Count > 0)
            {
                HexBlock nextBlock = blocksToEncode.Dequeue();
                r += nextBlock.effect.ToString() + ":";
                if (nextBlock.effect == BlockEffect.X)
                    r += ":::";
                else
                {
                    r += StripAlpha(nextBlock.color.ToString()) + ":";
                    r += nextBlock.hp.ToString() + ":";
                    r += nextBlock.score.ToString() + ":";
                }
            }
            Debug.Log("Encoded level: |" + r[0..^1] + "|");
            return r[0..^1]; // Remove final ":"
        }

        private string StripAlpha(string s)
        {
            // RGBA(0.412, 0.412, 0.412, 1.000)
            string[] parts = s.Split(',');
            return parts[0] + "," + parts[1] + "," + parts[2] + ")";
        }
    }

}