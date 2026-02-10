using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using QFramework;

namespace QFramework.SpaceWar
{
    public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IController, ICanSendEvent
    {
        public InventoryItem ItemData = new InventoryItem();
        [HideInInspector] public Transform OriginalParent;
        private CanvasGroup canvasGroup;

        public TMP_Text NameText;
        public Image IconImage;
        public Button ClickBtn;

        private bool mIsGhost = false;
        private DragItem mCurrentGhost;

        void Awake()
        {
            // 确保有 CanvasGroup 用于控制射线检测和透明度
            canvasGroup = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (mIsGhost) return; // 虚影不能再产生虚影

            // 1. 从对象池获取虚影
            var pool = this.GetSystem<IPoolSystem>();
            // 注意：这里确保名字与你 PoolSystem 里的 key 一致
            GameObject ghostGo = pool.Allocate("DragItem");
            mCurrentGhost = ghostGo.GetComponent<DragItem>();

            // 2. 初始化虚影数据
            mCurrentGhost.mIsGhost = true;
            mCurrentGhost.ItemData = new InventoryItem
            {
                Name = this.ItemData.Name,
                Level = this.ItemData.Level,
                Count = 1, // 虚影永远代表 1 个单位
                Description = this.ItemData.Description
            };
            mCurrentGhost.UpdateUI();

            // 3. 虚影视觉设置
            mCurrentGhost.transform.SetParent(transform.root);
            mCurrentGhost.canvasGroup.blocksRaycasts = false;
            mCurrentGhost.canvasGroup.alpha = 0.7f;

            // 4. 数据扣除逻辑（天平原则：提起时先减去）
            var sourceSlot = GetComponentInParent<EquipSlot>();
            if (sourceSlot != null)
            {
                // 如果从装备栏提起：只清空槽位，【不要】还给背包
                this.GetSystem<IInventorySystem>().ClearEquipSlotOnly(sourceSlot.Part);
            }
            else
            {
                // 如果从背包提起：从背包数据中减去 1
                this.GetSystem<IInventorySystem>().RemoveItem(this.ItemData.Name, this.ItemData.Level, 1);
            }

            // ...
            this.GetSystem<IAudioSystem>().PlaySound("UI_PickUp");


            // 发送刷新事件，让原位置的 UI 立即响应（变空或数量减少）
            this.SendEvent<OnInventoryChangedEvent>();

            // 关键：将后续的拖拽事件转交给虚影处理
            eventData.pointerDrag = mCurrentGhost.gameObject;
        }

        public void UpdateUI()
        {
            if (NameText)
            {
                // 只有数量大于1时才显示 (xN)
                string countText = ItemData.Count > 1 ? $" <color=blue>(x{ItemData.Count})</color>" : "";
                NameText.text = $"{ItemData.Name} Lv.{ItemData.Level}{countText}";
            }
        }

        // 以下方法主要由虚影执行
        public void OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!mIsGhost) return;

            // 恢复射线检测
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1.0f;

            // 如果松手时父物体还是 Root，说明没有被任何 Slot (OnDrop) 接收
            if (transform.parent == transform.root)
            {
                // 归还逻辑：虚影手里的这 1 个加回背包
                this.GetSystem<IInventorySystem>().AddItem(ItemData, 1);
                FinishGhost();
            }
        }

        /// <summary>
        /// 结束虚影生命周期（回收并刷新）
        /// </summary>
        public void FinishGhost()
        {
            this.SendEvent<OnInventoryChangedEvent>();
            this.GetSystem<IPoolSystem>().Recycle("DragItem", gameObject);
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}