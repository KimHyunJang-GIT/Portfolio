
/// <summary>
/// UI 디파인 정의
/// </summary>

namespace GameLogic.Define
{

    #region UI Fade

    /// <summary>
    /// 페이드 연출 방식 종류 (알파, 스케일 등)
    /// </summary>
    public enum FadeState
    {
        ALPHA = 0,    // 알파값을 이용한 페이드 (투명도)
        SCALE = 1,    // 스케일 값을 이용한 페이드 (크기 확대/축소)
    }

    /// <summary>
    /// 페이드 방향 정의
    /// </summary>
    public enum Fade
    {
        None,       // 페이드 없음
        In,         // 페이드 인 (점점 나타남)
        Out,        // 페이드 아웃 (점점 사라짐)
        InOut,      // 페이드 인 후 아웃 (왕복 애니메이션)
    }

    #endregion

}
