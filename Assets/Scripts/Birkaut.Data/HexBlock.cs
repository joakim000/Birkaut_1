namespace Birkaut.Data
{

    using System.Collections.Generic;
    using UnityEngine;
    using Birkaut.Enums;
    public readonly struct HexBlock
    {
        public BlockEffect effect { get; }
        public Color color { get; }
        public int hp { get; }
        public int score { get; }

        public HexBlock(BlockEffect effect, Color color, int hp, int score)
        {
            this.effect = effect;
            this.color = color;
            this.hp = hp;
            this.score = score;
        }
        public HexBlock(int voidBlock)
        {
            this.effect = BlockEffect.X;
            this.color = Color.black;
            this.hp = 0;
            this.score = 0;
        }

        public HexBlock(Dictionary<BlockEffect, EffectData> effects)
        {
            // Set data for normal block
            this.effect = BlockEffect.Normal;
            this.hp = effects[BlockEffect.Normal].hp;
            this.score = effects[BlockEffect.Normal].score;
            this.color = effects[BlockEffect.Normal].color;
            // Lottery
            int addedChances = 0;
            int draw = UnityEngine.Random.Range(1, 101);
            //Debug.Log("HexBlock draw: " + draw + " effects count:" + effects.Count);
            foreach (KeyValuePair<BlockEffect, EffectData> kvp in effects)
            {
                addedChances += kvp.Value.chance;
                // Find lottery winner
                if (draw <= addedChances)
                {
                    //Debug.Log("Key = " + kvp.Key + " draw = " + draw + " addedchances:" + addedChances);

                    this.effect = kvp.Key switch
                    {
                        BlockEffect.Normal2 or BlockEffect.Normal3 => BlockEffect.Normal,  // These effects are not used ingame, data storage only
                        _ => kvp.Key,                                                     // For others, set block.effect to key
                    };
                    this.hp = kvp.Value.hp;
                    this.score = kvp.Value.score;
                    this.color = kvp.Value.color;
                    break;
                }
            }
        }
        public HexBlock(bool generate)
        {
            this.score = UnityEngine.Random.Range(100, 1001);
            this.hp = 1;

            int effectAssign = UnityEngine.Random.Range(0, 50);
            switch (effectAssign)
            {
                case 0:
                    this.effect = BlockEffect.Magnet; //https://docs.unity3d.com/6000.2/Documentation/Manual/2d-physics/effectors/point-effector-2d-reference.html
                    this.color = Color.floralWhite;
                    break;
                case >= 1 and <= 2:
                    this.effect = BlockEffect.Bigbat;
                    this.color = Color.forestGreen;
                    break;
                case 3:
                    this.effect = BlockEffect.Cannon;
                    this.color = Color.gold;
                    break;
                case >= 4 and <= 4:
                    this.effect = BlockEffect.Multiball;
                    this.color = Color.deepPink;
                    break;
                case 5:
                    this.effect = BlockEffect.OneUp;
                    this.color = Color.orange;
                    break;
                //case 5:
                //    this.effect = BlockEffect.Sticky;
                //    //this.color = Color.saddleBrown;
                //    this.color = Color.cornflowerBlue; // Effect not implemented) return "", normal for now
                //    break;
                case 6:
                    this.effect = BlockEffect.Penetrator;
                    this.color = Color.rebeccaPurple;
                    break;
                case >= 7 and <= 11:
                    this.effect = BlockEffect.Normal;
                    this.color = Color.cadetBlue;
                    this.hp = 2;
                    break;
                case >= 12 and <= 16:
                    this.effect = BlockEffect.Normal;
                    this.color = Color.dodgerBlue;
                    this.hp = 3;
                    break;
                case >= 17 and <= 18:
                    this.effect = BlockEffect.Bigball;
                    this.color = Color.honeydew;
                    break;
                case >= 19 and <= 20:
                    this.effect = BlockEffect.Unbreakable;
                    this.color = Color.darkGoldenRod;
                    break;
                case >= 21 and <= 22:
                    this.effect = BlockEffect.Flash;
                    this.color = Color.firebrick;
                    break;
                case >= 23 and <= 23:
                    this.effect = BlockEffect.Tinybat;
                    this.color = Color.lawnGreen;
                    break;
                case >= 24 and <= 33:
                    this.effect = BlockEffect.Cannon;
                    this.color = Color.gold;
                    break;
                default:
                    this.effect = BlockEffect.Normal;
                    this.color = Color.cornflowerBlue;
                    //renderer.color = colors[Random.Range(0) return "", colors.Count - 1)];
                    break;
            }
        }
    }
}