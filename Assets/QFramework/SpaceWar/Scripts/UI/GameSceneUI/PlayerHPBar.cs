using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace QFramework.SpaceWar
{
    //public class HPBar : MonoBehaviour
    //{
    //    public TMP_Text HPText;

    //    // 用于更新显示的简易方法
    //    public void UpdateHP(int currentHP)
    //    {
    //        if (HPText != null)
    //        {
    //            HPText.text = currentHP.ToString();
    //        }
    //    }
    //}


    // 1. 实现 IController 接口
    public class PlayerHPBar : MonoBehaviour, IController
    {
        public TMP_Text HPText;

        //void Start()
        //{
        //    // 2. 获取 Model 
        //    var model = this.GetModel<GameModel>();

        //    // 3. 注册属性变化监听
        //    // RegisterWithInitValue 会在启动时立刻执行一次，确保初始值正确
        //    model.FinalMaxHP.RegisterWithInitValue(v =>
        //    {
        //        UpdateHP(v);
        //    }).UnRegisterWhenGameObjectDestroyed(gameObject);
        //}

        // HPBar.cs
        void Start()
        {
            // 1. 确保系统已经加载了最新的存档数据
            this.GetSystem<IInventorySystem>().Load();

            // 2. 强制重新计算一遍属性（这会更新 GameModel.FinalMaxHP）
            this.SendCommand<RefreshPlayerStatsCommand>();

            // 3. 绑定显示
            var model = this.GetModel<GameModel>();
            model.CurrentHP.RegisterWithInitValue(v => {
                UpdateHP(v);
            }).UnRegisterWhenGameObjectDestroyed(gameObject);


            //Debug.Log("游戏开始后的初始血量是  " + HPText.text);

            // 增加 InstanceID 来确认是不是同一个物体，或者是物体在不断生成
            Debug.Log($"[HPBar Start] 运行一次 ID: {gameObject.name} | 初始血量: {HPText.text}");
        }



        public void UpdateHP(int currentHP)
        {
            if (HPText != null)
            {
                HPText.text = currentHP.ToString();
            }
        }

        // 4. 实现架构接口
        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }

}