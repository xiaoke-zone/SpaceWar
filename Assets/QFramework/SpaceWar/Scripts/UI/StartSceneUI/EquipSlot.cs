using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using QFramework;

namespace QFramework.SpaceWar
{
    public class EquipSlot : MonoBehaviour, IDropHandler, IController
    {
        public EquipmentPart Part;
        public TMP_Text SlotNameText;

        [Header("新增加的引用")]
        public GameObject EquipDisplayRoot; // 装备显示的总根节点
        public TMP_Text ItemNameText;       // 显示装备名字和等级的文本

        //public void OnDrop(PointerEventData eventData)
        //{
        //    // 找到正在被拖拽的那个物体
        //    DragItem dragItem = eventData.pointerDrag.GetComponent<DragItem>();
        //    if (dragItem == null) return;

        //    // 检查部位是否匹配
        //    if (IsPartMatch(dragItem.ItemData.Name))
        //    {
        //        // 如果是从另一个槽位直接拖过来的，先通知系统把那个槽位清空
        //        EquipSlot sourceSlot = dragItem.GetComponentInParent<EquipSlot>();
        //        if (sourceSlot != null && sourceSlot != this)
        //        {
        //            this.GetSystem<IInventorySystem>().UnEquip(sourceSlot.Part);
        //        }

        //        // 【核心逻辑改变】：
        //        // 不再手动 SetParent，也不在这里销毁。
        //        // 仅仅通知系统：我要在这个部位穿这件装备。
        //        this.GetSystem<IInventorySystem>().Equip(Part, dragItem.ItemData);

        //        // 系统会发出 OnInventoryChangedEvent，BagPanel 收到后会调用下方的 UpdateDisplay
        //    }
        //    else
        //    {
        //        dragItem.ReturnToBag();
        //    }
        //}


        public void OnDrop(PointerEventData eventData)
        {
            // 这里接收到的 dragItem 就是上面代码生成的虚影
            DragItem ghostItem = eventData.pointerDrag.GetComponent<DragItem>();
            if (ghostItem == null) return;

            if (IsPartMatch(ghostItem.ItemData.Name))
            {
                // 逻辑：直接穿戴虚影里的那 1 个数据
                this.GetSystem<IInventorySystem>().Equip(Part, ghostItem.ItemData);

                // 任务完成，销毁/回收虚影
                ghostItem.FinishGhost();
            }
            else
            {
                // 类型不匹配，虚影自动触发 OnEndDrag 回到背包
                 
            }
        }

        /// <summary>
        /// 由 BagPanel 的 RefreshUI 调用，用来控制显示或隐藏
        /// </summary>
        public void UpdateDisplay(InventoryItem data)
        {
            if (data == null)
            {
                // 如果这个部位没装备，隐藏显示节点
                EquipDisplayRoot.SetActive(false);
            }
            else
            {
                // 如果有装备，显示并更新文字
                EquipDisplayRoot.SetActive(true);
                ItemNameText.text = $"{data.Name} Lv.{data.Level}";

                // 重要：把数据同步给它下面的 DragItem 脚本，这样你才能把它从槽位里拖出来
                var dragComp = EquipDisplayRoot.GetComponent<DragItem>();
                if (dragComp != null)
                {
                    dragComp.ItemData.Name = data.Name;
                    dragComp.ItemData.Level = data.Level;
                    dragComp.ItemData.Description = data.Description;
                    dragComp.ItemData.Count = 1; // 装备在身上的数量永远显示为 1
                }
            }
        }

        private bool IsPartMatch(string itemName)
        {
            if (Part == EquipmentPart.HP && itemName.Contains("生命")) return true;
            if (Part == EquipmentPart.Atk && itemName.Contains("攻击")) return true;
            if (Part == EquipmentPart.Crit && itemName.Contains("暴击")) return true;
            if (Part == EquipmentPart.CritDmg && itemName.Contains("爆伤")) return true;
            if (Part == EquipmentPart.Speed && itemName.Contains("射速")) return true;
            return false;
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}