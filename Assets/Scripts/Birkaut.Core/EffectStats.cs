using UnityEngine;
using Birkaut.Enums;
using System.Collections.Generic;
using TMPro;

namespace Birkaut.Game
{
    public class EffectStats
    {
        private BatCardinal? cardinal;
        private Dictionary<BlockEffect, int> stats;
        private TMP_Text text;
        private string cardinalText;

        public EffectStats(BatCardinal? cardinal, TMP_Text text)
        {
            this.cardinal = cardinal;
            this.text = text;
            stats = InitDictionary(cardinal);
            switch (cardinal)
            {
                case BatCardinal.N:
                    cardinalText = "\tNorth\n";
                    break;
                case BatCardinal.W:
                    cardinalText = "\tWest\n";
                    break;
                case BatCardinal.S:
                    cardinalText = "\tSouth\n";
                    break;
                case BatCardinal.E:
                    cardinalText = "\tEast\n";
                    break;
                default:
                    cardinalText = "\tBall\n";
                    break;
            }
            text.text = "";
        }

        private static Dictionary<BlockEffect, int> InitDictionary(BatCardinal? cardinal)
        {
            Dictionary<BlockEffect, int> d = new();
            if (cardinal == null)
            {
                //Ball
                d.Add(BlockEffect.Bigball, 0);
                d.Add(BlockEffect.Penetrator, 0);
            }
            else
            {
                //Bat
                d.Add(BlockEffect.Bigbat, 0);
                d.Add(BlockEffect.Cannon, 0);
                d.Add(BlockEffect.Magnet, 0);
                d.Add(BlockEffect.Sticky, 0);
                d.Add(BlockEffect.Tinybat, 0);
            }
            return d;
        }

        public void Update(BlockEffect be, int num)
        {
            bool empty = true;
            string t = cardinalText;
            if (stats.ContainsKey(be))
                stats[be] = num;
            foreach (KeyValuePair<BlockEffect, int> kvp in stats)
            {
                if (kvp.Value != 0)
                {
                    empty = false;
                    t +=  kvp.Key.ToString() + "\t " + kvp.Value + "\n";
                }
            }
            text.text = empty ? "" : t;
        }
    }
}
