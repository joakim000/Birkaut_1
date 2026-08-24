namespace Birkaut.Data
{

    using System.Collections.Generic;
    using UnityEngine;
    using Birkaut.Enums;

    public struct HighscoreEntry
    {
        public List<string> players;
        public int score;

        public HighscoreEntry(int score, string[] players)
        {
            this.score = score;
            this.players = new(players.Length);
            foreach (string s in players)
                this.players.Add(s);
        }
    }
    public class Highscores
    {
        public string campaignId;
        public string levelId;
        private List<HighscoreEntry> scores;
        public List<HighscoreEntry> Scores => scores;

        public Highscores()
        {
            scores = new();
        }
        public void newScore(int score, string[] players)
        {
            int nextHigher = scores.FindLastIndex(x => x.score >= score);
            //Debug.Log("nextHigher:" + nextHigher +"scores.count: "+ scores.Count);
            scores.Insert(++nextHigher, new HighscoreEntry(score, players));
            if (scores.Count > 100)
                scores.RemoveRange(100, 1);
        }

        public List<HighscoreEntry> topTen()
        {
            return scores.GetRange(0, 10);
        }
    }

    public class Campaign
    {
        public int id;
        public string Name;
        private int currentLevelId = 0;
        public int CurrentLevelId { get => currentLevelId; }
        private int currentScore = 0;
        public int CurrentScore => currentScore;
        public void AddToScore(int points) { currentScore += points; }

        public Highscores hs { get; set; }
        public SortedList<int, Level> levels;
        public SortedList<int, AutoLevel> autoLevels;
        public Dictionary<BlockEffect, EffectData> campaignEffects;

        public Campaign(string name, SortedList<int, AutoLevel> autoLevels)
        {
            this.Name = name;
            this.autoLevels = autoLevels;
            campaignEffects = new();
            this.levels = new();
            currentScore = 0;
        }
        public Campaign(string name, SortedList<int, AutoLevel> autoLevels, Dictionary<BlockEffect, EffectData> campaignEffects)
        {
            this.Name = name;
            this.autoLevels = autoLevels;
            this.campaignEffects = campaignEffects;
            this.levels = new();
            currentScore = 0;

        }

        //TODO Constructor for manual levels
        public Campaign(string name, SortedList<int, Level> levels)
        {
            this.Name = name;
            this.levels = levels;
            campaignEffects = new();
            this.levels = new();
            currentScore = 0;
        }

        public void Reset()
        {
            currentScore = 0;
            currentLevelId = 0;
        }

        public (bool, Level) NextLevel()
        {
            currentLevelId++;
            if (levels.ContainsKey(currentLevelId) && !autoLevels.ContainsKey(currentLevelId))
            {
                return (true, levels[currentLevelId]);
            }
            else if (autoLevels.ContainsKey(currentLevelId) && !levels.ContainsKey(currentLevelId))
            {
                return (true, new Level(autoLevels[currentLevelId]));
            }
            else if (!levels.ContainsKey(currentLevelId) && !autoLevels.ContainsKey(currentLevelId))
            {
                Debug.Log("No next level");
            }
            else if (levels.ContainsKey(currentLevelId) && autoLevels.ContainsKey(currentLevelId))
            {
                Debug.Log("Levels / autoLevels conflicting keys");
            }
            return (false, null);
        }

        public static Campaign Cp1()
        {
            SortedList<int, AutoLevel> autoLevels = new();
            autoLevels.Add(1, new AutoLevel("C1 L1", 7, 7, 0.1f));
            autoLevels.Add(2, new AutoLevel("C1 L2", 11, 17, 0.3f));
            autoLevels.Add(3, new AutoLevel("C1 L3", 13, 23, 0.2f));
            autoLevels.Add(4, new AutoLevel("C1 L4", 21, 31, 0.15f));
            autoLevels.Add(5, new AutoLevel("C1 L4", 27, 33, 0.15f));
            Campaign cp = new("First campaign", autoLevels);
            cp.id = 1;
            cp.hs = new Highscores();
            string[] p1 = { "AAA" };
            cp.hs.newScore(2000, p1);
            string[] p2 = { "AAA", "BBB" };
            cp.hs.newScore(2300, p2);
            return cp;
        }
        public static Campaign Cp2()
        {
            SortedList<int, AutoLevel> autoLevels = new();
            autoLevels.Add(1, new AutoLevel("C2 L1", 9, 9, 0.2f));
            autoLevels.Add(2, new AutoLevel("C2 L2", 11, 17, 0.3f));
            autoLevels.Add(3, new AutoLevel("C2 L3", 13, 23, 0.2f));
            autoLevels.Add(4, new AutoLevel("C2 L4", 21, 31, 0.15f));
            autoLevels.Add(5, new AutoLevel("C2 L4", 27, 33, 0.15f));
            Campaign cp = new("Another challenge", autoLevels);
            cp.id = 2;
            cp.hs = new Highscores();
            string[] p1 = { "AAA" };
            cp.hs.newScore(23000, p1);
            string[] p2 = { "AAA", "BBB", "CCC", "DDD" };
            cp.hs.newScore(242300, p2);
            return cp;
        }

        public static Campaign Cp3()
        {
            SortedList<int, AutoLevel> autoLevels = new();
            autoLevels.Add(1, new AutoLevel("C3 L1", 11, 11, 0.2f));
            autoLevels.Add(2, new AutoLevel("C3 L2", 11, 17, 0.3f));
            autoLevels.Add(3, new AutoLevel("C3 L3", 13, 23, 0.2f));
            autoLevels.Add(4, new AutoLevel("C3 L4", 21, 31, 0.15f));
            autoLevels.Add(5, new AutoLevel("C3 L4", 27, 33, 0.15f));
            Campaign cp = new("Third times the charm", autoLevels);
            cp.id = 3;
            cp.hs = new Highscores();
            string[] p1 = { "XYU" };
            cp.hs.newScore(23500, p1);
            string[] p2 = { "LBC", "ABC", "CCC", "DDD" };
            cp.hs.newScore(342300, p2);
            return cp;
        }

    }
}