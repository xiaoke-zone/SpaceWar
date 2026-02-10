using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace QFramework.SpaceWar
{
    public class EnemyHPBar : MonoBehaviour
    {
        public TMP_Text HPText;

        // 用于更新显示的简易方法
        public void UpdateHP(int currentHP)
        {
            if (HPText != null)
            {
                HPText.text = currentHP.ToString();
            }
        }
    }
     

}