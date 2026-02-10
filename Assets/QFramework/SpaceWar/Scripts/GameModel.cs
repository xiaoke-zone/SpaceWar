using QFramework;
using System;
using UnityEngine;

namespace QFramework.SpaceWar
{
    public class GameModel : AbstractModel
    { 

        // --- 新增：玩家等级，用于控制飞机模型形态 ---
        // 1:小飞机, 2:中型飞机, 3:大型飞机
        public BindableProperty<int> Level = new BindableProperty<int>(1);

        // 子弹属性
        public BindableProperty<int> BulletDamage = new BindableProperty<int>(1);
        public BindableProperty<int> BulletCount = new BindableProperty<int>(1);      // 子弹数量

         
        // 基础值（只读或仅通过永久升级改变） 
        public BindableProperty<int> BaseHP = new BindableProperty<int>(10);
        public BindableProperty<int> BaseAtk = new BindableProperty<int>(10);
        public BindableProperty<float> BaseCritRate = new BindableProperty<float>(0.05f);
        public BindableProperty<float> BaseCritDmg = new BindableProperty<float>(0.1f);
        public BindableProperty<float> BaseFireRate = new BindableProperty<float>(1.0f);



        // 游戏中的 值（只读或仅通过永久升级改变） 
        public BindableProperty<int> CurrentHP = new BindableProperty<int>();
        public BindableProperty<int> CurrentAtk = new BindableProperty<int>();
        public BindableProperty<float> CurrentCritRate = new BindableProperty<float>();
        public BindableProperty<float> CurrentCritDmg = new BindableProperty<float>();
        public BindableProperty<float> CurrentFireRate = new BindableProperty<float>();


        // 最终属性（面板显示的：基础 + 装备）
        public BindableProperty<int> FinalHP = new BindableProperty<int>();
        public BindableProperty<int> FinalAtk = new BindableProperty<int>();
        public BindableProperty<float> FinalCritRate = new BindableProperty<float>();
        public BindableProperty<float> FinalCritDmg = new BindableProperty<float>();
        public BindableProperty<float> FinalFireRate = new BindableProperty<float>();




        // 游戏成绩
        public BindableProperty<int> Score = new BindableProperty<int>(0);
        public BindableProperty<int> BestScore = new BindableProperty<int>(0);

        protected override void OnInit()
        {
            // 加载最高分
            BestScore.Value = UnityEngine.PlayerPrefs.GetInt("BestScore", 0);
            BulletCount.Value = 1;


            // 确保 CurrentHP 永远不会超过 FinalHP (上限)
            CurrentHP.Register(val => {
                if (val > FinalHP.Value)
                {
                    CurrentHP.SetValueWithoutEvent(FinalHP.Value);
                }
            });

            // 确保 FinalHP 永远不超 9999
            FinalHP.Register(val => {
                if (val > 9999)
                {
                    FinalHP.SetValueWithoutEvent(9999);
                }
            });


            // 1. 基础射速守护 (Base)
            BaseFireRate.Register(v => {
                float clamped = Mathf.Clamp(v, 0.1f, 2.0f);
                if (Mathf.Abs(v - clamped) > 0.001f) BaseFireRate.SetValueWithoutEvent(clamped);
            });

            // 2. 最终射速守护 (Final = Base + 装备)
            FinalFireRate.Register(v => {
                float clamped = Mathf.Clamp(v, 0.1f, 2.0f);
                if (Mathf.Abs(v - clamped) > 0.001f) FinalFireRate.SetValueWithoutEvent(clamped);
            });

            // 3. 局内射速守护 (Current = Final + 局内Buff)
            CurrentFireRate.Register(v => {
                float clamped = Mathf.Clamp(v, 0.1f, 2.0f);
                if (Mathf.Abs(v - clamped) > 0.001f) CurrentFireRate.SetValueWithoutEvent(clamped);
            });


            // 核心联动逻辑：监听分数变化
            Score.Register(newScore =>
            {
                // 更新最高分存档
                if (newScore > BestScore.Value)
                {
                    BestScore.Value = newScore;
                    PlayerPrefs.SetInt("BestScore", newScore);
                }

                if (newScore < 100)
                {
                    Level.Value = 1;
                }
                else if (newScore >= 100 && newScore < 1000)
                {
                    Level.Value = 2;
                }
                else
                {
                    Level.Value = 3;
                }
            });
        }


       
    }
}