using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;
using UnityEngine.SceneManagement;

namespace QFramework.SpaceWar
{
    public class ScoreView : MonoBehaviour, IController
    {
        public TMP_Text ScoreText;
        public TMP_Text BestScoreText; // 绑定最高分的文本


        [Header("功能按钮")]
        public Button BackToMenuButton;

        void Awake()
        {
            //mText = GetComponent<TMP_Text>();

            //// 自动监听分数变化并更新显示
            //this.GetModel<GameModel>().Score.RegisterWithInitValue(score =>
            //{
            //    mText.text = $"SCORE: {score}";
            //}).UnRegisterWhenGameObjectDestroyed(gameObject);


            //// 监听最高分数：无论是初始化加载，还是游戏中破纪录，都会自动执行这里
            //this.GetModel<GameModel>().BestScore.RegisterWithInitValue(bestScore =>
            //{
            //    BestScoreText.text = $"BEST: {bestScore}";
            //}).UnRegisterWhenGameObjectDestroyed(gameObject);

            var model = this.GetModel<GameModel>();

            // 监听当前分数
            model.Score.RegisterWithInitValue(score =>
            {
                ScoreText.text = $"SCORE: {score}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            // 监听最高分数：无论是初始化加载，还是游戏中破纪录，都会自动执行这里
            model.BestScore.RegisterWithInitValue(bestScore =>
            {
                BestScoreText.text = $"BEST: {bestScore}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);


            BackToMenuButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("StartScene");
            });
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;


    }
}