using QFramework;

namespace QFramework.SpaceWar
{
    public class AddScoreCommand : AbstractCommand
    {
        private readonly int mScore;
        public AddScoreCommand(int score) => mScore = score;

        protected override void OnExecute()
        {
             
            var model = this.GetModel<GameModel>();
            model.Score.Value += mScore;

            // 打印日志方便调试
            //UnityEngine.Debug.Log($"当前得分: {model.Score.Value}");

            // 如果超过最高分，更新最高分
            if (model.Score.Value > model.BestScore.Value)
            {
                model.BestScore.Value = model.Score.Value;
                UnityEngine.PlayerPrefs.SetInt("BestScore", model.BestScore.Value);
            }
        }
    }
}