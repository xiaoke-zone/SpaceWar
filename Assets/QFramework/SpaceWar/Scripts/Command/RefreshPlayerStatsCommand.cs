using UnityEngine;
using QFramework;

namespace QFramework.SpaceWar
{
    public class RefreshPlayerStatsCommand : AbstractCommand
    {
        protected override void OnExecute()
        {
            var model = this.GetModel<GameModel>();
            var invSystem = this.GetSystem<IInventorySystem>();

            // 1. 先重置为基础值
            // 1. 回归基础值
            //int totalHP = model.BaseMaxHP.Value;

            int totalHP = model.BaseHP.Value;
            int totalAtk = model.BaseAtk.Value;
            float totalCrit = model.BaseCritRate.Value;
            float totalCritDmg = model.BaseCritDmg.Value; 
            float totalFireRate = model.BaseFireRate.Value; // 比如这里是 1.0

       

            // 2. 直接从 System 的存档数据里计算，不依赖 UI 槽位
            foreach (EquipmentPart part in System.Enum.GetValues(typeof(EquipmentPart)))
            {
                var item = invSystem.GetEquippedItem(part);
                if (item != null)
                {
                    // 根据存档里的物品等级加成
                    if (part == EquipmentPart.HP) totalHP += item.Level * 10;
                    if (part == EquipmentPart.Atk) totalAtk += item.Level * 10;
                    if (part == EquipmentPart.Crit) totalCrit += item.Level * 0.01f;
                    if (part == EquipmentPart.CritDmg) totalCritDmg += item.Level * 0.05f;
                    if (part == EquipmentPart.Speed) totalFireRate -= item.Level * 0.02f;
                    // ... 其他部位判断
                }
            }
          


            // 3. 更新最终值，触发 UI 改变
            model.FinalHP.Value = totalHP;
            model.FinalAtk.Value = totalAtk;
            model.FinalCritRate.Value = totalCrit;
            model.FinalCritDmg.Value = totalCritDmg;
            model.FinalFireRate.Value = totalFireRate;
        }
    }

    
}