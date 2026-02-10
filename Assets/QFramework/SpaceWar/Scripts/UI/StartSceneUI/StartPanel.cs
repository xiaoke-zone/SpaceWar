using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.SpaceWar
{
    public class StartPanel : MonoBehaviour, IController, ICanSendEvent
    {
        [Header("UI 面板引用")]
        public GameObject StartMenuRoot; // 仅引用 StartPanel 自己的根节点

        [Header("按钮引用")]
        public Button BtnStart;
        public Button BtnBag; // 记得在 Inspector 拖入 BagButton
        public Button BtnExit;

        void Start()
        {
            // 1. 点击“开始游戏”，发出全局事件，然后关闭自己
            BtnStart.onClick.AddListener(() => {
                this.SendEvent<OpenLevelSelectEvent>();
                StartMenuRoot.SetActive(false);
            });

            BtnBag.onClick.AddListener(() => {
                this.SendEvent<OpenBagEvent>();
                StartMenuRoot.SetActive(false); // 隐藏主菜单
            });


            BtnExit.onClick.AddListener(() => {
                Application.Quit();
            });

            // 2. 监听返回事件，显示自己
            this.RegisterEvent<BackToStartMenuEvent>(e => {
                StartMenuRoot.SetActive(true);
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}