namespace Birkaut.Storage
{

    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using System.Text.RegularExpressions;
    using Birkaut.Data;
    using Birkaut.Enums;
    using Birkaut.Lib;


    public static class StoreData
    {
        // Magic
        public static string levelRefKey = "LevelRef";
        public static string levelKeyPrefix = "Level";

        public static SortedList<int, Level> levels;
        public static IList<int> loadedLevelIds;
        public static SortedSet<int> levelRef;

        public static void InitList()
        {
            levels = new();
            loadedLevelIds = levels.Keys;
            levelRef = new();
        }

        public static bool LoadLevelRef()
        {
            levelRef = new();
            string levelRefString;
            if (PlayerPrefs.HasKey(levelRefKey))
            {
                levelRefString = PlayerPrefs.GetString(levelRefKey);
                Debug.Log("Got levelRefString: " + levelRefString);
            }
            else
            {
                Debug.Log("The key " + levelRefKey + " does not exist");
                return false;
            }
            foreach (string s in levelRefString.Split(':', StringSplitOptions.RemoveEmptyEntries))
            {
                Debug.Log("String to parse: |" + s + "|");
                levelRef.Add(int.Parse(s));
            }
            Debug.Log("Loaded " + levelRef.Count + " levelrefs.");
            return true;
        }
        public static bool NewLevelRefFromLevelList()
        {
            levelRef.Clear();
            foreach (int id in loadedLevelIds)
                levelRef.Add(id);
            return true;
        }
        public static bool SaveLevelRef()
        {
            string levelRefString = "";
            foreach (int id in levelRef)
                levelRefString += id.ToString() + ":";
            PlayerPrefs.SetString(levelRefKey, levelRefString);
            PlayerPrefs.Save();
            return true;
        }
        public static (bool, Level) LoadLevel(int id)
        {
            if (PlayerPrefs.HasKey(levelKeyPrefix + id))
            {
                string levelString = PlayerPrefs.GetString(levelKeyPrefix + id);
                Level l = new(levelString);
                if (levels.TryAdd(l.LevelId, l))
                {
                    Debug.Log("Loaded level " + id);
                    return (true, l);
                }
                else
                {
                    Debug.Log("Failed to add level " + id + " / " + l.LevelId);
                    return (false, l);
                }
            }
            else
            {
                Debug.Log("The key " + levelKeyPrefix + id + " does not exist");
                return (false, null);
            }
        }
        public static bool SaveLevel(Level l)
        {
            string levelString = l.Encode();
            PlayerPrefs.SetString(levelKeyPrefix + l.LevelId, levelString);
            levelRef.Add(l.LevelId);
            _ = SaveLevelRef();
            PlayerPrefs.Save();
            Debug.Log("Saved level " + l.LevelId);
            return true;
        }
        public static bool AddLevel(Level l)
        {
            try
            {
                levels.Add(l.LevelId, l);
                levelRef.Add(l.LevelId);
            }
            catch (Exception e)
            {
                Debug.Log("Add level failed: " + e);
                return false;
            }
            return true;
        }
        public static bool RemoveLevel(Level l)
        {
            try
            {
                if (levelRef.Remove(l.LevelId))
                    return levels.Remove(l.LevelId);
                else
                    return false;
            }
            catch (Exception e)
            {
                Debug.Log("Remove level failed: " + e);
                return false;
            }
        }



    }

    public static class BaSerialization
    {
        private static RegexOptions options = RegexOptions.Singleline;

        public static string EffectsToXml(Dictionary<BlockEffect, EffectData> effects)
        {
            string x = "";
            x += "\t<effects>\n";
            foreach (KeyValuePair<BlockEffect, EffectData> kp in effects)
            {
                x += "\t\t<block type=\"" + kp.Key.ToString() + "\">\n";
                x += "\t\t\t<chance>" + kp.Value.chance.ToString() + "</chance>\n";
                x += "\t\t\t<hp>" + kp.Value.hp.ToString() + "</hp>\n";
                x += "\t\t\t<score>" + kp.Value.score.ToString() + "</score>\n";
                //x += "\t\t\t<blockcolor>" + ColorUtil.ColorStringToName(kp.Value.color.ToString()) + "</blockcolor>\n";
                x += "\t\t\t<blockcolor>" + kp.Value.color.ToName() + "</blockcolor>\n";
                x += "\t\t</block>\n";
            }
            x += "\t</effects>\n";
            return x;
        }
        public static Dictionary<BlockEffect, EffectData> EffectsFromXml(string effects)
        {
            Dictionary<BlockEffect, EffectData> r = new();
            string typePat = @"/<block type=.(?<TYPE>\w+)\W+<chance>(?<chance>\d+)<\/chance>\s*<hp>(?<hp>\d+)<\/hp>\s*<score>(?<score>\d+)<\/score>\s*<blockcolor>(?<color>\w+)<\/blockcolor>\s*<\/block>";
            List<string> types = new();
            foreach (Match m in Regex.Matches(effects, typePat, options))
            {
                r.Add((BlockEffect)Enum.Parse(typeof(BlockEffect), m.Groups["TYPE"].Value),
                    new EffectData(int.Parse(m.Groups["CHANCE"].Value), int.Parse(m.Groups["HP"].Value), int.Parse(m.Groups["SCORE"].Value), ColorUtil.ColorNameToNamedColor(m.Groups["COLOR"].Value)));
            }
            return r;
        }
        public static string AutoLevelToXml(AutoLevel level)
        {
            string x = "";
            x += "\t\t\t<level name=\"" + level.Name + "\">\n";
            x += "\t\t\t\t<rows>" + level.Rows + "</rows>\n";
            x += "\t\t\t\t<cols>" + level.Cols + "</cols>\n";
            x += "\t\t\t\t<voidchance>" + level.Voids + "</voidchance>\n";
            x += EffectsToXml(level.Effects);
            x += "\t\t\t</level>\n";
            return x;
        }
        public static string LevelToXml(Level level)
        {
            string x = "";
            x += "\t\t\t<level name=\"" + level.Name + "\">\n";
            x += "\t\t\t\t<id>" + level.Rows + "</id>\n";
            x += "\t\t\t\t<rows>" + level.Rows + "</rows>\n";
            x += "\t\t\t\t<cols>" + level.Cols + "</cols>\n";
            x += "\t\t\t\t<levelString>" + level.Encode() + "</levelString>\n";
            x += "\t\t\t</level>\n";
            return x;
        }

        public static string HighscoreEntryToXml(HighscoreEntry entry)
        {
            string x = "";
            x += "\t\t<entry>\n";
            x += "\t\t\t<score>" + entry.score + "</score>\n";
            x += "\t\t\t<players count=\"" + entry.players.Count + "\">\n";
            foreach (string player in entry.players)
            {
                x += "\t\t\t\t<player>" + player + "</player>\n";
            }
            x += "\t\t\t</players>\n";
            x += "\t\t</entry>\n";
            return x;
        }
        public static string HighscoreToXml(Highscores h)
        {
            string x = "";
            x += "\t<highscore>\n";
            if (h.campaignId != null)
                x += "\t\t<campaign>" + h.campaignId + "</campaign>\n";
            if (h.levelId != null)
                x += "\t\t<level>" + h.levelId + "</level>\n";
            foreach (HighscoreEntry entry in h.Scores)
                x += HighscoreEntryToXml(entry);
            x += "\t</highscore>\n";
            return x;
        }

        public static string CampaignToXml(Campaign c)
        {
            string x = "";
            x += "<campaign name=\"" + c.Name + "\">\n";
            x += "\t<autolevels>\n";
            foreach (KeyValuePair<int, AutoLevel> kvp in c.autoLevels)
            {
                x += "\t\t<order index=\"" + kvp.Key.ToString() + "\">\n";
                x += AutoLevelToXml(kvp.Value);
                x += "\t\t</order>\n";
            }
            x += "\t</autolevels>\n";
            x += "\t<levels>\n";
            foreach (KeyValuePair<int, Level> kvp in c.levels)
            {
                x += "\t\t<order index=\"" + kvp.Key.ToString() + "\">\n";
                x += LevelToXml(kvp.Value);
                x += "\t\t</order>\n";
            }
            x += "\t</levels>\n";
            x += EffectsToXml(c.campaignEffects);
            x += HighscoreToXml(c.hs);
            x += "</campaign>\n";
            return x;
        }
    }
}