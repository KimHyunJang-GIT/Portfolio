// 게임에서 사용하는 데이터 정의 영역

/// <summary>
/// Scene 데이터 정의
/// </summary>
namespace GameLogic.Datas
{
    #region Scene 관련 데이터

    /// <summary>
    /// 씬 정보와 관련된 데이터 클래스
    /// </summary>
    [System.Serializable]
    public class SceneData // BaseStageData
    {
        public string bgm;         // 씬에서 재생할 배경음악 파일 이름
        public string sceneName;   // 씬 이름
    }

    #endregion
}

