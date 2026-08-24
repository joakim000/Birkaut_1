namespace Birkaut.Data
{

    using UnityEngine;
    using System;
    using System.Collections.Generic;
    //using System.Xml.Serialization;
    //using System.IO;
    //using System.Xml;
    using Birkaut.MagicNumbers;


    public static class LevelUtil
    {
        public static int TotalBlocks(int inRows, int inCols)
        {
            int rows = inRows;
            int cols = inCols;

            int total = cols; // Cols in central row
            rows--;           // Central row handled
            cols--;           // One less col in next pair of rows
            while (rows > 0)
            {
                if (rows > 1) // At least a pair of rows left
                {
                    total += cols * 2;   // Cols for this pair
                    rows -= 2;           // This pair handled
                    cols -= 1;           // One less col in next pair
                }
                else // inRows was even, leaving a single row for last
                {
                    total += cols;      // Cols for this final single row
                    rows -= 1;          // Rows will now be 0 and end loop
                }
            }
            Debug.Log("Total blocks:" + total);
            return total;
        }
        public static Queue<Vector2> CalculateBlockPositions(int inRows, int inCols, float scale)
        {
            float rd = Magic.rowDistance * scale;
            float cd = Magic.colDistance * scale;
            Queue<Vector2> positions = new();
            Vector2 nextPos = Vector2.zero;
            var cols = inCols;
            bool offset = false;
            for (int row = 0; row < inRows; row++)
            {
                bool isOddRow = (row % 2 != 0);
                if (isOddRow)
                    offset = !offset; // Switch every two rows
                cols = isOddRow ? cols - 1 : cols;
                if (row > 0)
                {
                    int rowMultiplier = isOddRow ? (row + 1) / 2 : row / 2;
                    nextPos.y = isOddRow ? -(rd * rowMultiplier) : rd * rowMultiplier;
                }
                for (int col = 0; col < cols; col++)
                {
                    bool isOddCol = (col % 2 != 0);
                    int posMultiplier = 0;
                    if (col > 0)
                        posMultiplier = isOddCol ? (col + 1) / 2 : col / 2;
                    nextPos.x = offset ? -(cd / 2) : 0; // !!!
                    nextPos.x += isOddCol ? cd * posMultiplier : -(cd * posMultiplier);
                    //Debug.Log(row + ":" + col + "  x" + nextPos.x + "  y" + nextPos.y);
                    positions.Enqueue(nextPos);
                }
            }
            return positions;
        }

        public static Color ColorFromString(string s)
        {
            //Color.ToString() return format: RGBA(0.941, 0.973, 1.000, 1.000) 
            string[] delimiters = { "RGBA(", ", ", ")" };
            string[] parts = s.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
            //Debug.Log("Split color: |" + parts[0] + "|" + parts[1] + "|" + parts[2] + "|" + parts[3] + "|");
            //Color c = new(float.Parse(parts[0]), float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3]));
            Color c = new(float.Parse(parts[0]), float.Parse(parts[1]), float.Parse(parts[2])); // Without alpha
            return c;
        }

        public static string LeadingZeroes(int number, int wantedLength)
        {
            string s = number.ToString();
            string r = "";
            for (int i = 0; i < wantedLength - s.Length; i++) // Leading zeroes
                r += "0";
            return r + s;
        }

        public static Color EncodedColor(string ec)
        {
            return ec switch
            {
                "Green1" => Color.lawnGreen,
                "Green2" => Color.forestGreen,
                "Green3" => Color.darkGreen,
                "Blue1" => Color.cornflowerBlue,
                "Blue2" => Color.cadetBlue,
                "Blue3" => Color.dodgerBlue,
                "Red1" => Color.softRed,
                "Red2" => Color.red,
                "Red3" => Color.darkRed,
                "Yellow1" => Color.softYellow,
                "Yellow2" => Color.yellowNice,
                "Yellow3" => Color.yellow,
                "Gray1" => Color.lightSlateGray,
                "Gray2" => Color.gray,
                "Gray3" => Color.darkSlateGray,
                "White1" => Color.ghostWhite,
                "White2" => Color.whiteSmoke,
                "White3" => Color.navajoWhite,
                "Purple1" => Color.rebeccaPurple,
                "Purple2" => Color.mediumPurple,
                "Purple3" => Color.purple,
                "Pink1" => Color.lightPink,
                "Pink2" => Color.hotPink,
                "Pink3" => Color.deepPink,
                "Brown1" => Color.rosyBrown,
                "Brown2" => Color.saddleBrown,
                "Brown3" => Color.sandyBrown,
                "Orange1" => Color.orange,
                "Orange2" => Color.orangeRed,
                "Orange3" => Color.darkOrange,
                _ => Color.black,
            };
        }

        /*public static BlockEffect EncodedEffect(string ee)
        {
            return ee switch
            {
                "V" => BlockEffect.Void,
                "N" => BlockEffect.Normal,
                "B" => BlockEffect.Big,
                "C" => BlockEffect.Cannon,
                "S" => BlockEffect.Sticky,
                "X" => BlockEffect.Multiball,
                "M" => BlockEffect.Magnet,
                "P" => BlockEffect.Penetrator,
                "1" => BlockEffect.OneUp,
                "T" => BlockEffect.Tiny,
                "U" => BlockEffect.Unbreakable,
                _ => BlockEffect.Void,
            };
        }
        public static string EncodeEffect(BlockEffect b)
        {
            return b switch
            {
                BlockEffect.Void => "V",
                BlockEffect.Normal => "N",
                BlockEffect.Big => "B",
                BlockEffect.Cannon => "C",
                BlockEffect.Sticky => "S",
                BlockEffect.Multiball => "X",
                BlockEffect.Magnet => "M",
                BlockEffect.Penetrator => "P",
                BlockEffect.OneUp => "1",
                BlockEffect.Tiny => "T",
                BlockEffect.Unbreakable => "U",
                _ => "-"
            };
        }*/

        /*public static Color EncodedColor(string ec)
        {
            return ec switch
            {
                "G1" => Color.lawnGreen,
                "G2" => Color.forestGreen,
                "G3" => Color.darkGreen,
                "B1" => Color.cornflowerBlue,
                "B2" => Color.cadetBlue,
                "B3" => Color.dodgerBlue,
                "R1" => Color.softRed,
                "R2" => Color.red,
                "R3" => Color.darkRed,
                "Y1" => Color.softYellow,
                "Y2" => Color.yellowNice,
                "Y3" => Color.yellow,
                "A1" => Color.lightSlateGray,
                "A2" => Color.dimGray,
                "A3" => Color.darkSlateGray,
                "W1" => Color.ghostWhite,
                "W2" => Color.whiteSmoke,
                "W3" => Color.navajoWhite,
                "U1" => Color.rebeccaPurple,
                "U2" => Color.mediumPurple,
                "U3" => Color.purple,
                "I1" => Color.lightPink,
                "I2" => Color.hotPink,
                "I3" => Color.deepPink,
                "N1" => Color.rosyBrown,
                "N2" => Color.saddleBrown,
                "N3" => Color.sandyBrown,
                "O1" => Color.orange,
                "O2" => Color.orangeRed,
                "O3" => Color.darkOrange,
                _ => Color.black,
            };
        } */

        /*public static string EncodeColor(Color c)
        {
            if (c == Color.lawnGreen) return "G1";
            else if (c == Color.forestGreen) return "G2";
            else if (c == Color.darkGreen) return "G3";
            else if (c == Color.cornflowerBlue) return "B1";
            else if (c == Color.cadetBlue) return "B2";
            else if (c == Color.dodgerBlue) return "B3";
            else if (c == Color.softRed) return "R1";
            else if (c == Color.red) return "R2";
            else if (c == Color.darkRed) return "R3";
            else if (c == Color.softYellow) return "Y1";
            else if (c == Color.yellowNice) return "Y2";
            else if (c == Color.yellow) return "Y3";
            else if (c == Color.lightSlateGray) return "A1";
            else if (c == Color.dimGray) return "A2";
            else if (c == Color.darkSlateGray) return "A3";
            else if (c == Color.ghostWhite) return "W1";
            else if (c == Color.whiteSmoke) return "W2";
            else if (c == Color.navajoWhite) return "W3";
            else if (c == Color.rebeccaPurple) return "U1";
            else if (c == Color.mediumPurple) return "U2";
            else if (c == Color.purple) return "U3";
            else if (c == Color.lightPink) return "I1";
            else if (c == Color.hotPink) return "I2";
            else if (c == Color.deepPink) return "I3";
            else if (c == Color.rosyBrown) return "N1";
            else if (c == Color.saddleBrown) return "N2";
            else if (c == Color.sandyBrown) return "N3";
            else if (c == Color.orange) return "O1";
            else if (c == Color.orangeRed) return "O2";
            else if (c == Color.darkOrange) return "O3";
            else return "--";
        }*/

    }


    //public class ObjectSerializer<T> where T : class
    //{
    //    public static string Serialize(T obj)
    //    {
    //        XmlSerializer xsSubmit = new XmlSerializer(typeof(T));
    //        using (var sww = new StringWriter())
    //        {
    //            using (XmlTextWriter writer = new XmlTextWriter(sww) { Formatting = Formatting.Indented })
    //            {
    //                xsSubmit.Serialize(writer, obj);
    //                return sww.ToString();
    //            }
    //        }
    //    }
    //}
}