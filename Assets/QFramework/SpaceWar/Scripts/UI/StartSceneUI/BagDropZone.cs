//using UnityEngine;
//using UnityEngine.EventSystems;

//namespace QFramework.SpaceWar
//{
//    public class BagDropZone : MonoBehaviour, IDropHandler
//    {
//        public void OnDrop(PointerEventData eventData)
//        {
//            DragItem dragItem = eventData.pointerDrag.GetComponent<DragItem>();
//            if (dragItem != null)
//            {
//                // 将物体设回背包 Content 的子物体
//                dragItem.transform.SetParent(transform);
//                dragItem.ReturnToBag();
//            }
//        }
//    }
//}


using UnityEngine;
using UnityEngine.EventSystems;
using QFramework;

namespace QFramework.SpaceWar
{
    public class BagDropZone : MonoBehaviour, IDropHandler, IController
    {
        public void OnDrop(PointerEventData eventData)
        {
            // 此时拿到的是拖拽中的虚影 (Ghost)
            DragItem ghostItem = eventData.pointerDrag.GetComponent<DragItem>();

            if (ghostItem != null)
            {
                // 1. 数据逻辑：将虚影代表的那 1 个物品加回背包系统
                // 因为虚影在生成时已经从原位置（槽位或背包）扣除过了
                this.GetSystem<IInventorySystem>().AddItem(ghostItem.ItemData, 1);

                // 2. 视觉逻辑：由于 AddItem 会触发 RefreshUI，
                // RefreshUI 会根据最新的数据在背包 Content 下自动生成/显示格子。
                // 所以我们只需要让这个虚影消失（回收）即可。
                ghostItem.FinishGhost();
            }
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}