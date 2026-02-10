using UnityEngine;
using UnityEngine.UI;
using QFramework;
using UnityEngine.SceneManagement;
using TMPro;

namespace QFramework.SpaceWar
{
    public class GameOverPanel : MonoBehaviour, IController
    {
        public TMP_Text FinalScoreText;
        public Button RestartButton;
        public Button HomeButton; // 新增：返回主页按钮引用

        void Awake()
        {
            // 初始隐藏
            gameObject.SetActive(false);

            // 监听游戏结束事件
            this.RegisterEvent<OnGameOverEvent>(e =>
            {
                Show();
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            // 1. 重新开始逻辑
            RestartButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            });

            // 2. 新增：返回开始页面逻辑
            HomeButton.onClick.AddListener(() =>
            {
                // 加载你的开始场景
                SceneManager.LoadScene("StartScene");
            });
        }

        private void Show()
        {
            gameObject.SetActive(true);

            // 获取最终分数显示
            var finalScore = this.GetModel<GameModel>().Score.Value;
            FinalScoreText.text = $"FINAL SCORE: {finalScore}";

            // 停止怪物生成
            this.GetSystem<IEnemySpawnSystem>().StopSpawn();

            // 如果你希望游戏结束时时间停止，可以取消下面注释
            // Time.timeScale = 0; 
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}