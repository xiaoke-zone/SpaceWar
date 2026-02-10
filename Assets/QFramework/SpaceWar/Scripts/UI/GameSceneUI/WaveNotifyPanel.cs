using UnityEngine;
using TMPro;
using QFramework;
using System.Collections;

namespace QFramework.SpaceWar
{
    public class WaveNotifyPanel : MonoBehaviour, IController
    {
        public TMP_Text NotifyText;
        public GameObject VisualRoot; // 新增：拖入包含背景和文字的父节点

        private int mLastWave = -1;

        void Start()
        {
            // 关键：不要 SetActive(false) 脚本所在的物体
            // 只隐藏视觉部分
            if (VisualRoot) VisualRoot.SetActive(false);
            mLastWave = -1;
        }

        void Update()
        {
            var diffSystem = this.GetSystem<IDifficultySystem>();
            int currentWave = diffSystem.GetCurrentWave();

            // 只有当检测到波次切换时才触发
            if (currentWave != mLastWave)
            {
                mLastWave = currentWave;
                ShowWaveNotify(currentWave, diffSystem);
            }
        }

        private void ShowWaveNotify(int wave, IDifficultySystem system)
        {
            StopAllCoroutines();

            int total = system.GetTotalWaves();
            int remaining = total - wave;

            if (system.IsLastWave())
            {
                NotifyText.text = "<color=#FF4500>【 警告：最后一波 】</color>\n<size=80%>BOSS 即将降临</size>";

                // 最后一波播放警告音
                this.GetSystem<IAudioSystem>().PlaySound("Warning_Final");

            }
            else
            {
                NotifyText.text = $"第 {wave} 波\n<size=70%>剩余波次: {remaining}</size>";


                // 普通切换播放提示音
                this.GetSystem<IAudioSystem>().PlaySound("Wave_Next");
            }
 

            StartCoroutine(NotifyAnim());
        }

        IEnumerator NotifyAnim()
        {
            // 显示视觉根节点
            if (VisualRoot) VisualRoot.SetActive(true);

            yield return new WaitForSeconds(3f);

            // 隐藏视觉根节点
            if (VisualRoot) VisualRoot.SetActive(false);
        }

        public IArchitecture GetArchitecture() => SpaceWarApp.Interface;
    }
}