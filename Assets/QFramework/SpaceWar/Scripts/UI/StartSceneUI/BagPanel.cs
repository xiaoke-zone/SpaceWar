using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;
using System.Collections.Generic;
using System.Linq;

namespace QFramework.SpaceWar
{
    public class BagPanel : MonoBehaviour, IController, ICanSendEvent
    {
        [Header("UI 根节点")]
        public GameObject BagRoot;

        [Header("列表容器")]
        public Transform Content;
        // 注意：现在我们通过名字从 PoolSystem 加载，Prefab 仅作为备用或参考
        public string ItemPrefabPath = "DragItem";

        [Header("功能按钮")]
        public Button BtnBack;

        // 记录当前背包正在使用的格子，方便回收
        private List<GameObject> mActiveItems = new List<GameObject>();

        void Start()
        {
            BagRoot.SetActive(false);

            this.RegisterEvent<OpenBagEvent>(e => {
                BagRoot.SetActive(true);
                RefreshUI();
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            this.RegisterEvent<OnInventoryChangedEvent>(e => {
                if (this != null && BagRoot != null && BagRoot.activeSelf)
                {
                    RefreshUI();
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            BtnBack.onClick.AddListener(() => {
                this.SendEvent<BackToStartMenuEvent>();
                BagRoot.SetActive(false);
            });
        }

        private void RefreshUI()
        {
            var poolSystem = this.GetSystem<IPoolSystem>();
            var invSystem = this.GetSystem<IInventorySystem>();

            // 1. 回收当前所有正在显示的背包格子
            foreach (var item in mActiveItems)
            {
                poolSystem.Recycle(ItemPrefabPath, item);
            }
            mActiveItems.Clear();

            // 2. 刷新【装备槽】 (静态刷新，不涉及对象池)
            // 找到场景中所有的 EquipSlot 脚本
            EquipSlot[] slots = Object.FindObjectsOfType<EquipSlot>();
            foreach (var slot in slots)
            {
                var equippedData = invSystem.GetEquippedItem(slot.Part);
                // 调用我们在 EquipSlot 里新写的 UpdateDisplay 方法
                slot.UpdateDisplay(equippedData);
            }

            // 3. 刷新【背包列表】 (从对象池分配)
            var items = invSystem.GetItems();
            foreach (var data in items)
            {
                GameObject go = poolSystem.Allocate(ItemPrefabPath);
                go.transform.SetParent(Content);
                go.transform.localScale = Vector3.one;
                go.transform.localPosition = Vector3.zero;

                // 设置数据
                var dragItem = go.GetComponent<DragItem>();
                UpdateDragItemData(dragItem, data);

                mActiveItems.Add(go);
            }

            // 4. 强制刷新布局并更新战斗属性
            Canvas.ForceUpdateCanvases();
            this.SendCommand<RefreshPlayerStatsCommand>();
        }

        //private void UpdateDragItemData(DragItem dragItem, InventoryItem data)
        //{
        //    dragItem.OriginalParent = Content;

        //    // 深度拷贝数据
        //    dragItem.ItemData.Name = data.Name;
        //    dragItem.ItemData.Level = data.Level;
        //    dragItem.ItemData.Count = data.Count;
        //    dragItem.ItemData.Description = data.Description;

        //    // UI 表现
        //    if (dragItem.NameText != null)
        //    {
        //        string countText = data.Count > 1 ? $" <color=blue>(x{data.Count})</color>" : "";
        //        dragItem.NameText.text = $"{data.Name} Lv.{data.Level}{countText}";
        //    }

        //    if (dragItem.ClickBtn != null)
        //    {
        //        dragItem.ClickBtn.onClick.RemoveAllListeners();
        //        dragItem.ClickBtn.onClick.AddListener(() => {
        //            Debug.Log($"<color=green>物品详情: {data.Description}</color>");
        //        });
        //    }
        //}

        private void UpdateDragItemData(DragItem dragItem, InventoryItem data)
        {
            dragItem.OriginalParent = Content;
            dragItem.ItemData.Name = data.Name;
            dragItem.ItemData.Level = data.Level;
            dragItem.ItemData.Count = data.Count;
            dragItem.ItemData.Description = data.Description;

            dragItem.UpdateUI(); // 直接调用 DragItem 内部的刷新逻辑

            // 检查按钮是否存在再赋值，防止报错
            if (dragItem.ClickBtn != null)
            {
                dragItem.ClickBtn.onClick.RemoveAllListeners();
                dragItem.ClickBtn.onClick.AddListener(() => {
                    Debug.Log($"详情: {data.Description}");
                });
            }
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}