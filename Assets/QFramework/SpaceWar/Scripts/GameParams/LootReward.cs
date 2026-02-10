using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace QFramework.SpaceWar
{
    [System.Serializable]
    public class LootReward
    {
        public string Name;
        public string Description;
        public Sprite Icon;
        public string Rarity; // 稀有度：普通、稀有、史诗
        public System.Action OnApply; // 属性加成回调
    }


    [Serializable]
    public class InventoryItem
    {
        public string Name;        // 奖励名称 (如: 生命强化)
        public int Level;          // 等级 (对应关卡数)
        public int Count;          // 持有数量 (同等级同名称的可堆叠)
        public string Description; // 描述
    }

    [Serializable]
    public class InventoryData
    {
        // 存储所有物品
        public List<InventoryItem> Items = new List<InventoryItem>();

        // 记录装备状态：部位 -> 物品唯一标识
        // 例如：HP -> "生命强化|Lv.2"
        public Dictionary<EquipmentPart, string> EquippedItems = new Dictionary<EquipmentPart, string>();
    }


    public enum EquipmentPart
    {
        HP,      // 生命
        Atk,
        Crit,    // 暴击
        CritDmg, // 爆伤
        Speed    // 速度
    }


}
