using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.SpaceWar
{
    public class LevelSelectPanel : MonoBehaviour, IController, ICanSendEvent
    {
        [Header("UI 面板引用")]
        public GameObject LevelSelectRoot; // 引用自己的根节点

        [Header("按钮引用")]
        public Button BtnBack;
        public Button[] LevelButtons;

        void Start()
        {
            // 初始隐藏自己
            LevelSelectRoot.SetActive(false);

            // 1. 监听打开事件
            this.RegisterEvent<OpenLevelSelectEvent>(e => {
                LevelSelectRoot.SetActive(true);
                RefreshLevelButtons(); // 激活时刷新
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            // 2. 返回逻辑：发出信号并隐藏自己
            BtnBack.onClick.AddListener(() => {
                this.SendEvent<BackToStartMenuEvent>();
                LevelSelectRoot.SetActive(false);
            });

            // 3. 绑定关卡按钮
            for (int i = 0; i < LevelButtons.Length; i++)
            {
                int levelIndex = i + 1;
                LevelButtons[i].onClick.AddListener(() => {
                    this.SendCommand(new EnterLevelCommand(levelIndex));
                });
            }
        }

        private void RefreshLevelButtons()
        {
            int unlockedCount = PlayerPrefs.GetInt("UnlockedLevel", 1);
            var maxLevel = this.GetSystem<ILevelSystem>().MaxLevelCount;

            for (int i = 0; i < LevelButtons.Length; i++)
            {
                if (i >= maxLevel)
                {
                    LevelButtons[i].gameObject.SetActive(false);
                    continue;
                }
                int levelNum = i + 1;
                bool isUnlocked = levelNum <= unlockedCount;
                LevelButtons[i].interactable = isUnlocked;

                var colors = LevelButtons[i].colors;
                colors.normalColor = isUnlocked ? Color.white : Color.gray;
                LevelButtons[i].colors = colors;
            }
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}