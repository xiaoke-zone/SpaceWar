
using System;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    [Serializable]
    public class LevelConfigTable // 整个表的包装类
    {
        public List<LevelConfig> Configs = new List<LevelConfig>();
    }

    [Serializable]
    public class LevelConfig
    {
        public int Id;
        public int TotalMinutes;
        public float DifficultyMult;
    }
}