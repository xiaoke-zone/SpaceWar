using UnityEngine;
using QFramework;
using TMPro;
using UnityEngine.UI;

namespace QFramework.SpaceWar
{
    public class PlayerInfoPanel : MonoBehaviour, IController,  ICanSendEvent
    {

        [Header("UI 根节点")]
        public GameObject PlayerInfoRoot;


        public TMP_Text HPText;
        public TMP_Text AtkText;
        public TMP_Text CritText;
        public TMP_Text CritDmgText;
        public TMP_Text SpeedText;


        [Header("功能按钮")]
        public Button BtnBack;



        void Start()
        {
            // 初始隐藏
            PlayerInfoRoot.SetActive(false);

            // 1. 监听打开背包事件
            this.RegisterEvent<OpenBagEvent>(e => {
                PlayerInfoRoot.SetActive(true); 
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            // 3. 返回逻辑
            BtnBack.onClick.AddListener(() => {
                this.SendEvent<BackToStartMenuEvent>();
                PlayerInfoRoot.SetActive(false);
            });

            var model = this.GetModel<GameModel>();

            // 监听最终属性的变化
            model.FinalHP.RegisterWithInitValue(v => HPText.text = $"最大生命: {v}").UnRegisterWhenGameObjectDestroyed(gameObject);
            model.FinalAtk.RegisterWithInitValue(v => AtkText.text = $"攻击: {v}").UnRegisterWhenGameObjectDestroyed(gameObject);
            model.FinalCritRate.RegisterWithInitValue(v => CritText.text = $"暴击率: {v * 100:F1}%").UnRegisterWhenGameObjectDestroyed(gameObject);
            model.FinalCritDmg.RegisterWithInitValue(v => CritDmgText.text = $"爆伤倍率: {v * 100:F0}%").UnRegisterWhenGameObjectDestroyed(gameObject);
            model.FinalFireRate.RegisterWithInitValue(v => SpeedText.text = $"射击间隔: {v:F2}s").UnRegisterWhenGameObjectDestroyed(gameObject);

            // 初始计算一次
            this.SendCommand<RefreshPlayerStatsCommand>();
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
         
    }
}