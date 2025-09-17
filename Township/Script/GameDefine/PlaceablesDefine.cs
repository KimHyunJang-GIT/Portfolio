/// <summary>
/// GridPlaceable 디파인 정의
/// </summary>

namespace GameLogic.Define
{
    #region Grid 관련 열거형

    /// <summary>
    /// 그리드 모드 상태 (현재 어떤 작업 상태인지 구분)
    /// </summary>
    public enum GridPlacementState
    {
        Default,           // 기본 상태 (아무것도 안 함)
        Build,             // 건설 모드 (배치 중)
        Edit,              // 건설물 수정
        Planting,          // 씨앗 뿌리기 (작물 심기)
        Harvest,           // 수확
    }

    /// <summary>
    /// 개별 그리드 셀에 배치된 오브젝트의 상태
    /// </summary>
    public enum GridEntityState
    {
        None,
        UnderConstruction,   // 건설 중 상태
        Idle,                // 대기 상태 (일 안 함)
        Working              // 작업 중 (예: 자라는 중, 생산 중 등)
    }

    #endregion
}
