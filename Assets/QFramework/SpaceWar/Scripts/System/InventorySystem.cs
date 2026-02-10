using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary; // 引入二进制格式化器
using UnityEngine;

namespace QFramework.SpaceWar
{
    public interface IInventorySystem : ISystem
    {
        void AddReward(string name, int level, string desc);
        List<InventoryItem> GetItems();
        void Save();
        void Load();
        void AddOneItem(string name, int level);
        void RemoveOneItem(string name, int level);
        void AddItem(InventoryItem item, int amount = 1);
        void RemoveItem(string name, int level, int amount = 1);
        void ClearEquipSlotOnly(EquipmentPart part);
        void Equip(EquipmentPart part, InventoryItem item);
        void UnEquip(EquipmentPart part);
        InventoryItem GetEquippedItem(EquipmentPart part);
    }

    public class InventorySystem : AbstractSystem, IInventorySystem
    {
        private InventoryData mData = new InventoryData();

        protected override void OnInit()
        {
            Load();
        }

        public void Save()
        {
            // 获取二进制文件存储路径（建议修改后缀名，如 .dat 或 .sav）
            string path = GamePathConfig.InventorySavePath;

            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    // 将整个 mData 对象序列化并写入文件
                    formatter.Serialize(stream, mData);
                }
                Debug.Log($"<color=cyan>[Inventory] 二进制存档成功: {path}</color>");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[Inventory] 存档失败: {e.Message}");
            }
        }

        public void Load()
        {
            string path = GamePathConfig.InventorySavePath;

            if (File.Exists(path))
            {
                try
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    using (FileStream stream = new FileStream(path, FileMode.Open))
                    {
                        // 反序列化并赋值
                        mData = (InventoryData)formatter.Deserialize(stream) ?? new InventoryData();
                        Debug.Log($"<color=cyan>[Inventory] 二进制读档完成</color>");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[Inventory] 读档失败(可能文件损坏或版本不兼容): {e.Message}");
                    mData = new InventoryData();
                }
            }
            else
            {
                mData = new InventoryData();
            }
        }

        // --- 以下逻辑保持不变，因为它们只操作内存中的 mData ---

        public void AddReward(string name, int level, string desc)
        {
            var existingItem = mData.Items.FirstOrDefault(i => i.Name == name && i.Level == level);
            if (existingItem != null) existingItem.Count++;
            else
            {
                mData.Items.Add(new InventoryItem { Name = name, Level = level, Count = 1, Description = desc });
            }
            Save();
            this.SendEvent<OnInventoryChangedEvent>();
        }

        public List<InventoryItem> GetItems() => mData.Items;

        public void AddItem(InventoryItem item, int amount = 1)
        {
            var existingItem = mData.Items.FirstOrDefault(i => i.Name == item.Name && i.Level == item.Level);
            if (existingItem != null) existingItem.Count += amount;
            else
            {
                mData.Items.Add(new InventoryItem { Name = item.Name, Level = item.Level, Count = amount, Description = item.Description });
            }
            Save();
            this.SendEvent<OnInventoryChangedEvent>();
        }

        public void RemoveItem(string name, int level, int amount = 1)
        {
            var item = mData.Items.FirstOrDefault(i => i.Name == name && i.Level == level);
            if (item != null)
            {
                item.Count -= amount;
                if (item.Count <= 0) mData.Items.Remove(item);
                Save();
                this.SendEvent<OnInventoryChangedEvent>();
            }
        }

        public void AddOneItem(string name, int level) => AddItem(new InventoryItem { Name = name, Level = level }, 1);
        public void RemoveOneItem(string name, int level) => RemoveItem(name, level, 1);

        public void Equip(EquipmentPart part, InventoryItem item)
        {
            if (mData.EquippedItems.ContainsKey(part)) UnEquip(part);
            string itemID = $"{item.Name}|{item.Level}";
            mData.EquippedItems[part] = itemID;
            Save();
            this.SendEvent<OnInventoryChangedEvent>();
        }

        public void ClearEquipSlotOnly(EquipmentPart part)
        {
            if (mData.EquippedItems.ContainsKey(part))
            {
                mData.EquippedItems.Remove(part);
                Save();
            }
        }

        public void UnEquip(EquipmentPart part)
        {
            if (mData.EquippedItems.TryGetValue(part, out string id))
            {
                var split = id.Split('|');
                mData.EquippedItems.Remove(part);
                AddOneItem(split[0], int.Parse(split[1]));
                Save();
                this.SendEvent<OnInventoryChangedEvent>();
            }
        }

        public InventoryItem GetEquippedItem(EquipmentPart part)
        {
            if (mData.EquippedItems.TryGetValue(part, out string id))
            {
                var split = id.Split('|');
                return new InventoryItem { Name = split[0], Level = int.Parse(split[1]), Count = 1 };
            }
            return null;
        }
    }
}