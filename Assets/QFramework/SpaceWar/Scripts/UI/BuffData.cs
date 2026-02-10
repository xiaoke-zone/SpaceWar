using UnityEngine;
using QFramework;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

namespace QFramework.SpaceWar
{
    // Buff 类型枚举
    public enum BuffType { AtkUp, FireRateUp, CritRateUp, CritDmgUp }
    // 稀有度枚举
    public enum BuffRarity { Common, Rare }

    public class BuffData
    {
        public string Name;
        public string Description;
        public BuffType Type;
        public BuffRarity Rarity;
    }

    //// 定义升级事件（解决之前的报错）
    //public struct OnLevelUpEvent { public bool IsEpic; }
}